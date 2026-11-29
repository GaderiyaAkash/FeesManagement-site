using FeesManagementSystem.Models;

namespace FeesManagementSystem.Services
{
    public interface IReceiptService
    {
        Receipt? GetReceiptById(int receiptId);
        Receipt? GetReceiptByNumber(string receiptNumber);
        IEnumerable<Receipt> GetAllReceipts();
        IEnumerable<Receipt> GetReceiptsByStudent(int studentId);
        string GenerateReceiptNumber();
        bool CreateReceipt(Receipt receipt);
        byte[] GeneratePdfReceipt(Receipt receipt, Settings settings);
    }
}
