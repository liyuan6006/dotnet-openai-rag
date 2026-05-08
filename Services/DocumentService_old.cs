namespace EnterpriseAIDemo.Services
{
    public class DocumentService_old
    {
        public async Task<string> SearchDocuments(string userQuestion)
        {
            // VERY simplified RAG
            // Later this becomes vector search

            string path = Path.Combine("Data", "wiretransfer.txt");

            return await File.ReadAllTextAsync(path);
        }
    }
}
