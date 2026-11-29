using System;
using System.Collections.Generic;
using System.IO;


namespace CET2007_Assignment1_Abel
{
[TestClass]
public class SaveDataManagerTests
{
    // MSTest creates a new instance of this class for every test, so each test gets its own folder.
    private readonly string _folder =
        Path.Combine(Path.GetTempPath(), "DuelTests_" + Guid.NewGuid().ToString("N"));

    [TestCleanup]
    public void Cleanup()
    {
        if (Directory.Exists(_folder))
            Directory.Delete(_folder, true);
    }

    private SaveDataManager Manager() { return new SaveDataManager(_folder); }

    private void WriteFile(string name, string content)
    {
        Directory.CreateDirectory(_folder);
        File.WriteAllText(Path.Combine(_folder, name), content);
    }

    private static DuelSaveData SampleRecord(string outcome)
    {
        return new DuelSaveData
        {
            Date = DateTime.Now,
            PlayerName = "A",nameof 
            PlayerType = "Trooper",
            EnemyName = "B",
            EnemyType = "Trooper",
            Outcome = outcome,
            Rounds = 3
        };
    }

    [TestMethod]
    public void LoadCharacters_MissingFile_ThrowsFileNotFoundException()
    {
        Expect.Throws<FileNotFoundException>(() => Manager().LoadCharacters());
    }

    [TestMethod]
    public void LoadCharacters_MalformedJson_ThrowsInvalidDataException()
    {
        WriteFile("characters.json", "{ this is not json ]");

        Expect.Throws<InvalidDataException>(() => Manager().LoadCharacters());
    }

    [TestMethod]
    public void LoadCharacters_UnknownType_ThrowsInvalidDataException()
    {
        WriteFile("characters.json",
            "[{\"Id\":1,\"Name\":\"X\",\"Type\":\"Dragon\",\"Health\":10,\"Attack\":5,\"Defence\":5}]");

        Expect.Throws<InvalidDataException>(() => Manager().LoadCharacters());
    }

    [TestMethod]
    public void LoadCharacters_DuplicateIds_ThrowsInvalidDataException()
    {
        WriteFile("characters.json",
            "[{\"Id\":1,\"Name\":\"A\",\"Type\":\"Trooper\",\"Health\":10,\"Attack\":5,\"Defence\":5}," +
            "{\"Id\":1,\"Name\":\"B\",\"Type\":\"Trooper\",\"Health\":10,\"Attack\":5,\"Defence\":5}]");

        Expect.Throws<InvalidDataException>(() => Manager().LoadCharacters());
    }

    [TestMethod]
    public void LoadCharacters_EmptyList_ThrowsInvalidDataException()
    {
        WriteFile("characters.json", "[]");

        Expect.Throws<InvalidDataException>(() => Manager().LoadCharacters());
    }

    [TestMethod]
    public void SaveThenLoad_RoundTripsTheRoster()
    {
        SaveDataManager manager = Manager();
        List<Character> original = CharacterFactory.CreateDefaultRoster();

        manager.SaveCharacters(original);
        List<Character> loaded = manager.LoadCharacters();

        Assert.AreEqual(original.Count, loaded.Count);
        for (int i = 0; i < original.Count; i++)
        {
            Assert.AreEqual(original[i].Id, loaded[i].Id);
            Assert.AreEqual(original[i].Name, loaded[i].Name);
            Assert.AreEqual(original[i].CharacterType, loaded[i].CharacterType);
            Assert.AreEqual(original[i].MaxHealth, loaded[i].MaxHealth);
            Assert.AreEqual(original[i].Attack, loaded[i].Attack);
            Assert.AreEqual(original[i].Defence, loaded[i].Defence);
        }
    }

    [TestMethod]
    public void LoadDuelHistory_MissingFile_ReturnsEmptyList()
    {
        Assert.AreEqual(0, Manager().LoadDuelHistory().Count);
    }

    [TestMethod]
    public void AppendDuelResult_AccumulatesRecords()
    {
        SaveDataManager manager = Manager();

        Assert.IsNull(manager.AppendDuelResult(SampleRecord("PlayerWon")));
        Assert.IsNull(manager.AppendDuelResult(SampleRecord("EnemyWon")));

        List<DuelSaveData> history = manager.LoadDuelHistory();
        Assert.AreEqual(2, history.Count);
        Assert.AreEqual("EnemyWon", history[1].Outcome);
    }

    [TestMethod]
    public void AppendDuelResult_DamagedHistory_IsBackedUpAndRestarted()
    {
        WriteFile("duels.json", "not json at all");
        SaveDataManager manager = Manager();

        string warning = manager.AppendDuelResult(SampleRecord("PlayerWon"));

        Assert.IsNotNull(warning);
        Assert.IsTrue(File.Exists(Path.Combine(_folder, "duels.json.corrupt")));
        Assert.AreEqual(1, manager.LoadDuelHistory().Count);
    }
}
}


