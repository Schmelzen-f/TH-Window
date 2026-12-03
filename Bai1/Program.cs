
Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.WriteLine("=== Chuong trinh doan so ===");

Random random = new Random();
int targetNumber = random.Next(100, 1000);
string targetString = targetNumber.ToString();

int attempt = 1, MAX_GUESS = 10;
string guess, feedback = "";

while (feedback != "+++" && attempt <= MAX_GUESS)
{
    Console.Write("Lan doan thu {0}: ", attempt);
    guess = Console.ReadLine();

    // Kiem tra du lieu nhap
    if (guess == null || guess.Length != 3 ||
        !int.TryParse(guess, out int soDoan) ||
        soDoan < 100 || soDoan > 999)
    {
        Console.WriteLine("=> Vui long nhap mot so co dung 3 chu so (100-999).");
        continue;
    }

    // Xu ly phan hoi
    feedback = GetNhomnhom(targetString, guess);
    Console.WriteLine("Phan hoi tu may tinh: {0}", feedback);

    attempt++;
}

// Kiem tra thang hoac thua
if (feedback == "+++")
{
    Console.WriteLine("Nguoi choi da doan dung! Tro choi ket thuc sau {0} lan doan.", attempt - 1);
}
else
{
    Console.WriteLine("Nguoi choi thua cuoc. So can doan la: {0}", targetNumber);
}

Console.WriteLine("Nhan phim bat ky de thoat...");
Console.ReadKey();


// Ham kiem tra ket qua doan
static string GetNhomnhom(string target, string guess)
{
    string feedback = "";
    bool[] daSuDung = new bool[3];

    // Buoc 1: Kiem tra dung so va dung vi tri
    for (int i = 0; i < 3; i++)
    {
        if (target[i] == guess[i])
        {
            feedback += "+";
            daSuDung[i] = true;
        }
    }

    // Buoc 2: Kiem tra dung so nhung sai vi tri
    for (int i = 0; i < 3; i++)
    {
        if (target[i] != guess[i])
        {
            for (int j = 0; j < 3; j++)
            {
                if (!daSuDung[j] && guess[i] == target[j])
                {
                    feedback += "?";
                    daSuDung[j] = true;
                    break;
                }
            }
        }
    }

    return feedback;
}
