using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace bảncodefinal
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("===== CHƯƠNG TRÌNH TÍNH BIỂU THỨC BẰNG STACK =====");
            Console.WriteLine();

            while (true)
            {
                try
                {
                    // Nhập biểu thức
                    Console.Write("Nhập biểu thức Infix: ");
                    string expression = Console.ReadLine();

                    // Gọi hàm Evaluate()
                    EvalResult result = ExpressionEvaluator.Evaluate(expression);

                    Console.WriteLine();
                    Console.WriteLine("========== KẾT QUẢ ==========");

                    // Hiển thị biểu thức hậu tố
                    Console.WriteLine("Postfix: " + result.Postfix);

                    // Hiển thị kết quả
                    Console.WriteLine("Kết quả: " + result.Result.ToString("F2"));

                    Console.WriteLine();

                    // Hiển thị các bước chuyển đổi
                    Console.WriteLine("===== CÁC BƯỚC CHUYỂN INFIX → POSTFIX =====");

                    foreach (string step in result.InfixToPostfixSteps)
                    {
                        Console.WriteLine(step);
                    }

                    Console.WriteLine();

                    // Hiển thị các bước tính postfix
                    Console.WriteLine("===== CÁC BƯỚC TÍNH POSTFIX =====");

                    foreach (string step in result.PostfixEvalSteps)
                    {
                        Console.WriteLine(step);
                    }

                    Console.WriteLine();
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Lỗi: " + ex.Message);
                }

                Console.WriteLine();

                // Hỏi tiếp tục
                Console.Write("Tiếp tục? (y/n): ");
                string choose = Console.ReadLine();

                if (choose.ToLower() != "y")
                    break;

                Console.Clear();
            }

            Console.WriteLine();
            Console.WriteLine("Đã thoát chương trình.");
            Console.ReadLine();
        }

    }

    // CLASS EvalResult - LỚP CHỨA KẾT QUẢ

    public class EvalResult
    {
        // Postfix: biểu thức hậu tố sau khi chuyển đổi
        public string Postfix { get; set; } = " ";

        // Result: giá trị tính toán cuối cùng
        public double Result { get; set; }

        // Các bước chuyển Infix → Postfix (Shunting-Yard)
        public List<string> InfixToPostfixSteps { get; set; } = null;

        // Các bước tính Postfix bằng stack số
        public List<string> PostfixEvalSteps { get; set; } = null;
    }


    // CLASS ExpressionEvaluator - LỚP CHÍNH

    public static class ExpressionEvaluator
    {

        // HÀM Priority() - ĐỘ ƯU TIÊN TOÁN TỬ
        // * / (2) > + - (1)

        private static int Priority(char op)
        {
            if (op == '+' || op == '-') return 1;  // + - ưu tiên thấp
            if (op == '*' || op == '/') return 2;  // * / ưu tiên cao
            return 0;                              // Không phải toán tử
        }

        // HÀM 1: InfixToPostfix() - CHUYỂN TRUNG TỐ → HẬU TỐ
        // Thuật toán Shunting-Yard

        public static Tuple<string, List<string>> InfixToPostfix(string infix)
        {
            // opStack: stack lưu toán tử + ngoặc
            Stack<char> opStack = new Stack<char>();

            // output: chuỗi hậu tố đang xây dựng
            StringBuilder output = new StringBuilder();

            // steps: ghi lại từng bước để debug
            List<string> steps = new List<string>();

            int i = 0;  // con trỏ duyệt infix
            while (i < infix.Length)
            {
                char c = infix[i];

                // Bỏ qua space
                if (c == ' ') { i++; continue; }


                // XỬ LÝ SỐ (nguyên/thực)
                // Đọc hết số liền nhau + dấu chấm

                if (char.IsDigit(c) || c == '.')
                {
                    StringBuilder num = new StringBuilder();
                    while (i < infix.Length && (char.IsDigit(infix[i]) || infix[i] == '.'))
                        num.Append(infix[i++]);  // i++ ở đây để duyệt tiếp
                    output.Append(num).Append(' ');  // Thêm số + space vào output
                    steps.Add("Số \"" + num + "\" -> Output: " + output.ToString().Trim());
                    continue;  // Quay lại while, KHÔNG i++ nữa
                }

                // XỬ LÝ NGOẶC MỞ '('
                // Push thẳng vào stack

                if (c == '(')
                {
                    opStack.Push(c);
                    steps.Add("'" + c + "' → push stack. Stack: [" + StackStr(opStack) + "]");
                }

                // XỬ LÝ NGOẶC ĐÓNG ')'
                // Pop stack ra output đến khi gặp '('

                else if (c == ')')
                {
                    // Pop tất cả toán tử đến khi gặp '('
                    while (opStack.Count > 0 && opStack.Peek() != '(')
                        output.Append(opStack.Pop()).Append(' ');

                    // Kiểm tra lỗi thiếu '('
                    if (opStack.Count == 0)
                        throw new Exception("Lỗi: Thiếu '(' tương ứng với ')'.");

                    opStack.Pop();  // Bỏ '(' ra khỏi stack
                    steps.Add("')' → pop đến '('. Output: " + output.ToString().Trim() + " Stack: [" + StackStr(opStack) + "]");
                }
                // XỬ LÝ TOÁN TỬ + - * /

                else if (c == '+' || c == '-' || c == '*' || c == '/')
                {

                    // ĐẶC BIỆT: XỬ LÝ SỐ ÂM
                    // -3+5 hoặc (-3*2)

                    if (c == '-' && (i == 0 || infix[i - 1] == '(' || infix[i - 1] == ' '))
                    {
                        i++;  // Bỏ qua dấu -
                        StringBuilder num = new StringBuilder("-");
                        while (i < infix.Length && (char.IsDigit(infix[i]) || infix[i] == '.'))
                            num.Append(infix[i++]);
                        output.Append(num).Append(' ');
                        steps.Add("Số âm \"" + num + "\" -> Output: " + output.ToString().Trim());
                        continue;
                    }

                    // SHUNTING-YARD CORE:
                    // Pop các toán tử ưu tiên >= hiện tại
                    // Rồi push toán tử hiện tại

                    while (opStack.Count > 0 &&
                           opStack.Peek() != '(' &&  // Không pop nếu gặp '('
                           Priority(opStack.Peek()) >= Priority(c))
                        output.Append(opStack.Pop()).Append(' ');

                    opStack.Push(c);
                    steps.Add("'" + c + "' → Output: " + output.ToString().Trim() + " Stack: [" + StackStr(opStack) + "]");
                }
                else
                {
                    throw new Exception("Lỗi: Ký tự không hợp lệ '" + c + "'.");
                }
                i++;  // i++ bình thường (không phải số)
            }
            // CUỐI CÙNG: Pop hết stack ra output
            while (opStack.Count > 0)
            {
                if (opStack.Peek() == '(')
                    throw new Exception("Lỗi: Dấu '(' thừa hoặc thiếu ')' tương ứng.");
                output.Append(opStack.Pop()).Append(' ');
            }
            string postfix = output.ToString().Trim();
            steps.Add("Kết quả Postfix: \"" + postfix + "\"");
            return new Tuple<string, List<string>>(postfix, steps);
        }

        // HÀM 2: EvaluatePostfix() - TÍNH HẬU TỐ
        // Dùng stack số

        public static Tuple<double, List<string>> EvaluatePostfix(string postfix)
        {
            // valStack: stack lưu số
            Stack<double> valStack = new Stack<double>();
            List<string> steps = new List<string>();
            int stepNo = 1;

            // Tách tokens bằng space
            string[] tokens = postfix.Split(' ');

            foreach (string token in tokens)
            {
                // Bỏ qua empty token
                if (string.IsNullOrEmpty(token)) continue;


                // TOKEN LÀ SỐ → PUSH STACK

                if (double.TryParse(token, NumberStyles.Any, CultureInfo.InvariantCulture, out double num))
                {
                    valStack.Push(num);
                    steps.Add("Bước " + stepNo++ + ": Push(" + token + ") -> Stack: [" + StackStr(valStack) + "]");
                    continue;
                }

                // TOKEN LÀ TOÁN TỬ → POP 2 SỐ, TÍNH, PUSH KQ
                // LƯU Ý: POP b trước (phải), POP a sau (trái)

                if (token.Length == 1 && "+-*/".Contains(token[0]))
                {
                    if (valStack.Count < 2)
                        throw new Exception("Lỗi: Biểu thức không hợp lệ (thiếu toán hạng).");

                    double b = valStack.Pop();  // Hàng phải
                    double a = valStack.Pop();  // Hàng trái

                    double res;
                    char op = token[0];
                    if (op == '+') res = a + b;
                    else if (op == '-') res = a - b;
                    else if (op == '*') res = a * b;
                    else if (op == '/')
                    {
                        if (b == 0) throw new Exception("Lỗi: Không thể chia cho 0.");
                        res = a / b;
                    }
                    else throw new Exception("Lỗi: Toán tử không hợp lệ '" + token + "'.");

                    valStack.Push(res);
                    steps.Add("Bước " + stepNo++ + ": " + a + " " + token + " " + b + " = " + res.ToString("F2") + " -> Stack: [" + StackStr(valStack) + "]");
                    continue;
                }

                throw new Exception("Lỗi: Token không hợp lệ '" + token + "'");
            }

            // Phải còn đúng 1 số trong stack
            if (valStack.Count != 1)
                throw new Exception("Lỗi: Biểu thức không hợp lệ.");

            return new Tuple<double, List<string>>(valStack.Pop(), steps);
        }

        // HÀM CHÍNH: Evaluate() - GỌI TỪ NGOÀI
        // Kết hợp 2 bước trên

        public static EvalResult Evaluate(string expression)
        {
            if (string.IsNullOrWhiteSpace(expression))
                throw new Exception("Vui lòng nhập biểu thức!");

            // Bước 1: Chuyển Infix → Postfix
            Tuple<string, List<string>> convertResult = InfixToPostfix(expression.Trim());

            // Bước 2: Tính Postfix
            Tuple<double, List<string>> evalResult = EvaluatePostfix(convertResult.Item1);

            // Tạo kết quả đầy đủ
            EvalResult result = new EvalResult();
            result.Postfix = convertResult.Item1;
            result.Result = evalResult.Item1;
            result.InfixToPostfixSteps = convertResult.Item2;
            result.PostfixEvalSteps = evalResult.Item2;

            return result;
        }

        // HÀM TIỆN ÍCH: StackStr() - IN STACK
        // Stack.ToArray() = đỉnh→đáy → Reverse = đáy→đỉnh
        private static string StackStr<T>(Stack<T> stack)
        {
            if (stack.Count == 0) return "empty";
            T[] arr = stack.ToArray();     // đỉnh→đáy
            Array.Reverse(arr);            // đảo: đáy→đỉnh
            return string.Join(",", arr.Select(x => x.ToString()));
        }
    }
}

