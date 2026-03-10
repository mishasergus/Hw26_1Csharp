using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;

namespace Hw26_1Server
{

    internal class Server
    {
        public static Dictionary<string, List<string>> recipes = new Dictionary<string, List<string>>{
    {
        "Борщ",
        new List<string> { "буряк", "капуста", "картопля", "м'ясо", "морква", "цибуля", "томатна паста" }
    },
    {
        "Олів'є",
        new List<string> { "ковбаса", "картопля", "морква", "яйця", "горошок", "солоні огірки", "майонез" }
    },
    {
        "Грецький салат",
        new List<string> { "фета", "томати", "огірки", "оливки", "червона цибуля", "оливкова олія" }
    },
    {
        "Деруни",
        new List<string> { "картопля", "цибуля", "яйце", "борошно", "сметана" }
    },
    {
        "Паста Карбонара",
        new List<string> { "спагеті", "бекон", "вершки", "сир пармезан", "жовток", "часник" }
    },
    {
        "Омлет",
        new List<string> { "яйця", "молоко", "вершкове масло", "сіль", "зелень" }
    },
    {
        "Брауні",
        new List<string> { "чорний шоколад", "вершкове масло", "цукор", "яйця", "борошно", "какао" }
    },
    {
        "Піца Маргарита",
        new List<string> { "тісто", "томатний соус", "сир моцарела", "базилік", "оливкова олія" }
    },
    {
        "Лимонад",
        new List<string> { "вода", "лимон", "цукор", "м'ята", "лід" }
    },
    {
        "Сендвіч",
        new List<string> { "хліб", "шинка", "сир", "салат", "гірчиця" }
    },
    {
        "Вареники з вишнею",
        new List<string> { "борошно", "вода", "вишня", "цукор", "дрібка солі" }
    },
    {
        "Плов",
        new List<string> { "рис", "м'ясо", "морква", "цибуля", "часник", "спеції" }
    },
    {
        "Сирники",
        new List<string> { "сир домашній", "яйце", "цукор", "борошно", "ванілін" }
    },
    {
        "Гуакамоле",
        new List<string> { "авокадо", "лайм", "кінза", "червона цибуля", "перець чилі" }
    },
    {
        "Гарбузовий суп",
        new List<string> { "гарбуз", "вершки", "цибуля", "імбир", "насіння гарбуза" }
    },
    {
        "Котлета по-київськи",
        new List<string> { "куряче філе", "вершкове масло", "кріп", "панірувальні сухарі", "яйце" }
    },
    {
        "Салат Цезар",
        new List<string> { "куряче філе", "салат айсберг", "сухарики", "сир пармезан", "соус цезар" }
    },
    {
        "Млинці",
        new List<string> { "молоко", "борошно", "яйця", "олія", "цукор" }
    },
    {
        "Різотто",
        new List<string> { "рис арборіо", "бульйон", "біле вино", "вершкове масло", "пармезан" }
    },
    {
        "Тости з авокадо",
        new List<string> { "хліб цільнозерновий", "авокадо", "яйце пашот", "сіль", "перець" }
    }
};
        static void Main(string[] args)
        {
            Console.InputEncoding = Encoding.UTF8;
            Console.OutputEncoding = Encoding.UTF8;
            Socket reciver = new Socket(
                AddressFamily.InterNetwork,
                SocketType.Dgram,
                ProtocolType.Udp);

            IPEndPoint localendpoint = new IPEndPoint(
                IPAddress.Any,
                5000);

            reciver.Bind(localendpoint);

            while (true)
            {
                EndPoint remoteendpoint = new IPEndPoint(
                    IPAddress.Any,
                    0);
                byte[] buffer = new byte[4096];
                int size = reciver.ReceiveFrom(buffer, ref remoteendpoint);
                string text = Encoding.UTF8.GetString(buffer, 0, size);
                List<string> list = text.Split("|").ToList();
                bool[] isValid = new bool[recipes.Count];
                for (int i = 0; i < recipes.Count; i++)
                {
                    isValid[i] = true;
                }
                list.RemoveAt(list.Count - 1);
                foreach (string item in list) {
                    Console.WriteLine(item + "|");
                }
                int ind = 0;
                foreach (List<string> l in recipes.Values) {
                    Console.WriteLine(recipes.Keys.ToList()[ind]);
                    //if (ind == 17)
                    //{
                    //    Console.WriteLine("");
                    //}
                    foreach (string s in l)
                    {
                        if (!list.Contains(s))
                        {
                            isValid[ind] = false;
                            break;
                        }
                    }
                    ind++;
                }
                ind = 0;
                string result = "";

                foreach (bool b in isValid) {
                    if (b)
                    {
                        result += recipes.Keys.ToList()[ind] + ", ";
                    }
                    ind++;
                }

                byte[] data = Encoding.UTF8.GetBytes(result);
                reciver.SendTo(data, remoteendpoint);

            }
        }
    }
}
