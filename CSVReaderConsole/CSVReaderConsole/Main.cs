using System;
using System.Net;
using System.Text;

class Program
{
    readonly static System.Text.Encoding WINDOWS1251 = Encoding.GetEncoding(1251);
    readonly static System.Text.Encoding UTF8 = Encoding.UTF8;

    static void Main()
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

        string remoteUrl = "http://guap.ru/data/sveden/education/tab2.csv";
        WebClient myWebClient = new WebClient();

        var myDataBuffer = myWebClient.DownloadString(remoteUrl);

        //byte[] download = System.Text.Encoding.GetEncoding("windows-1251").GetBytes(myDataBuffer);

        Encoding utf8 = Encoding.GetEncoding("UTF-8");
        Encoding win1251 = Encoding.GetEncoding("Windows-1251");

        byte[] utf8Bytes = win1251.GetBytes(myDataBuffer);
        byte[] win1251Bytes = Encoding.Convert(utf8, win1251, utf8Bytes);

        Console.WriteLine(win1251.GetString(win1251Bytes));
    }
}