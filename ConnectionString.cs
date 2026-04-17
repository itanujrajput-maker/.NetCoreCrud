namespace Feb19Crud
{
    public static class ConnectionString
    {

        private static string cs = "server=.\\SQLEXPRESS;Database=crudDb;Trusted_Connection=True;";
        public static string dbsc { get => cs; }
    }
}
