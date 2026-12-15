using System;
using static QueryMutilator.Core.RandomProvider;

namespace QueryMutilator.Core
{
    public interface IRandomProvider
    {
        ICharacterAvailability AvailableCharcters { get; set; }
        int Seed { get; }
        SeedAssignmentMechanism SeedType { get; }

        bool GetBool();
        bool GetBool(double percentage);
        bool GetBool(int odds);
        string GetChar();
        string GetChar(CharacterType characterType);
        DateTime GetDate(DateTime minimumValue, DateTime maximumValue);
        DateTime GetDate(TimeSpan maximumAge);
        string GetDigit();
        string GetLetter();
        string GetLowercaseLetter();
        double GetNumber(double minValue, double maxValue);
        float GetNumber(float minValue, float maxValue);
        int GetNumber(int minValue, int maxValue);
        long GetNumber(long minValue, long maxValue);
        short GetNumber(short minValue, short maxValue);
        string GetString(int length);
        string GetString(int length, CharacterType characterType);
        string GetString(RandomTextOptions randomTextOptions);
        string GetString(StringLengthOptions lengthOptions, CharacterType characterType);
        string GetUppercaseLetter();
    }
}