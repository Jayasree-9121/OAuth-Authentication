namespace AssetManagement.Concerns.Edge
{
    public static class Tables
    {
        public static string EdgeMachine = "[dbo].[EdgeMachine]";
    }

    public static class Queries
    {
        public static string GetEdgeMachineByName = $"SELECT * FROM {Tables.EdgeMachine} WHERE [ServerName] = @ServerName";

        public static string AddEdgeMachine = $"INSERT INTO {Tables.EdgeMachine}" +
            $"([ServerName], [ServerIP], [VirtualIP], [RouterID], [NetworkInterface], [HAPassword], [MQTTUsername], [MQTTPassword])" +
            $"VALUES (@ServerName, @ServerIP, @VirtualIP, @RouterID, @NetworkInterface, @HAPassword, @MQTTUserName, @MQTTPassword)";

        public static string UpdateEdgeMachineById = $"UPDATE {Tables.EdgeMachine}" +
            $"SET " +
                $"[ServerName] = @ServerName, [ServerIP] = @ServerIP, [VirtualIP] = @VirtualIP, [RouterID] = @RouterID, [NetworkInterface] = @NetworkInterface, [HAPassword] = @HAPassword," +
                $"[MQTTUsername] = @MQTTUserName, [MQTTPassword] = @MQTTPassword, [IsEnabled] = @IsEnabled, [UpdatedTimestampUTC] = @UpdatedTimestampUTC" +
            $"WHERE [EdgeMachineID] = @EdgeMachineID";
    }
}
