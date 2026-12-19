namespace FlashCards.Core;

/// <summary>Объект, который умеет превращать своё состояние в текст (JSON) и восстанавливать его обратно.</summary>
public interface ISerializable
{
    /// <summary>Состояние объекта в виде JSON-текста.</summary>
    string Serialize();

    /// <summary>Заменить состояние объекта данными из JSON-текста.</summary>
    void Deserialize(string json);
}
