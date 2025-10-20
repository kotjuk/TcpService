using System;
using System.Net;
using System.Net.Sockets;
using System.Text;

class TCP_Server
{
    public static void Main()
    {
        TcpListener server = null;
        try
        {
            int port = 12345;
            IPAddress localAddr = IPAddress.Parse("127.0.0.1");
            server = new TcpListener(localAddr, port);
            server.Start();
            Console.WriteLine("Server started...");

            while (true)
            {
                Console.Write("Waiting for a connection... ");
                TcpClient client = server.AcceptTcpClient();
                Console.WriteLine("Connected!");

                NetworkStream stream = client.GetStream();
                byte[] bytes = new byte[1000];
                int i = stream.Read(bytes, 0, bytes.Length);

                if (i > 0)
                {
                    string data = Encoding.ASCII.GetString(bytes, 0, i);
                    Console.WriteLine("Received: {0}", data);

                    string response = ProcessMessage(data);
                    byte[] msg = Encoding.UTF8.GetBytes(response);

                    stream.Write(msg, 0, msg.Length);
                    Console.WriteLine("Sent: {0}", response);
                }
                client.Close();
            }
        }
        catch (SocketException ex)
        {
            Console.WriteLine("SocketException: {0}", ex);
        }
        finally
        {
            server?.Stop();
        }
    }

    private static string ProcessMessage(string message)
    {
        if (IsMathExpression(message))
        {
            return ProcessMathOperation(message);
        }
        return "Ввел: " + message;
    }

    private static bool IsMathExpression(string input)
    {
        string[] parts = input.Split(' ');
        return parts.Length == 3 && double.TryParse(parts[0], out _) && double.TryParse(parts[2], out _);
    }

    private static string ProcessMathOperation(string command)
    {
        try
        {
            string[] parts = command.Split(' ');
            double num1 = Convert.ToDouble(parts[0]);
            string operation = parts[1];
            double num2 = Convert.ToDouble(parts[2]);
            double result;

            switch (operation)
            {
                case "+":
                    result = num1 + num2;
                    break;
                case "-":
                    result = num1 - num2;
                    break;
                case "*":
                    result = num1 * num2;
                    break;
                case "/":
                    if (num2 == 0)
                        return "Ошибка: Деление на ноль";
                    result = num1 / num2;
                    break;
                default:
                    return "Ошибка: Неизвестная операция";
            }
            return result.ToString();
        }
        catch (Exception)
        {
            return "Ошибка: Некорректный ввод";
        }
    }
}
