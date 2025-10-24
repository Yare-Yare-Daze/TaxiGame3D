
using UnityEngine;
using UnityEngine.Serialization;

namespace YG
{
    [System.Serializable]
    public class SavesYG
    {
        // "Технические сохранения" для работы плагина (Не удалять)
        public int idSave;
        public bool isFirstSession = true;
        public string language = "ru";
        public bool promptDone;

        // Тестовые сохранения для демо сцены
        // Можно удалить этот код, но тогда удалите и демо (папка Example)
        public int money = 1;                       // Можно задать полям значения по умолчанию
        public string newPlayerName = "Hello!";
        public bool[] openLevels = new bool[3];

        // Ваши сохранения
        
        public float soundValue = 1;
        public float musicValue = 1;
        public string languageStr;
        public int moneyValue;
        public int currentCarIndex = 0;
        public float maxDriftPoints = 0;
        public bool[] boughtCars = new bool[10];
        public bool[,] openedTownLevel = new bool[3,3];

        public float[] levelsTimeSpent = new float[9];
        public string[] levelsTimeSpentStr = new string[9];
        public float[] levelsAveragePatience = new float[9];
        public float[] levelsDriftPoints = new float[9];
        
        //public string serializedLevelsInfo;

        //public LevelInfo[] levelsInfo = new LevelInfo[9];
        
        // Поля (сохранения) можно удалять и создавать новые. При обновлении игры сохранения ломаться не должны


        // Вы можете выполнить какие то действия при загрузке сохранений
        public SavesYG()
        {
            // Допустим, задать значения по умолчанию для отдельных элементов массива
            openLevels[1] = true;
            openedTownLevel[0, 0] = true;
            
            for (int i = 0; i < 9; i++)
            {
                levelsTimeSpent[i] = float.MaxValue;
            }
        }
    }
}
