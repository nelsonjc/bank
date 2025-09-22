namespace Bank.Domain.Interfaces
{
    public interface IPasswordService
    {
        bool CheckPassword(string hash, string password, bool passEncripted = false);
        string GenerateHash(string password);
        string GeneratePassFromEncryptPass(string base64Cipher);
    }
}
