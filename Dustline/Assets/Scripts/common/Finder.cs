using UnityEngine;

public static class Finder
{
    private static AppController appController;
    public static AppController AppController
    {
        get
        {
            if (appController == null)
                appController = AddOrGetWithTag<AppController>("AppController");
            return appController;
        }
    }
    
    private static LevelController levelController;
    public static LevelController LevelController
    {
        get
        {
            if (levelController == null)
                levelController = GetWithTag<LevelController>("GameController");
            return levelController;
        }
    }

    private static PlayerManager playerManager;
    public static PlayerManager PlayerManager
    {
        get
        {
            if (playerManager == null)
                playerManager = GetWithTag<PlayerManager>("GameController");
            return playerManager;
        }
    }

    private static RaceTimes raceTimes;
    public static RaceTimes RaceTimes
    {
        get
        {
            if (raceTimes == null)
                raceTimes = AddOrGetWithTag<RaceTimes>("AppController");
            return raceTimes;
        }
    }

    private static T GetWithTag<T>(string tag) where T : class
    {
        var gameObject = GameObject.FindWithTag(tag);
        if (gameObject == null) return null;
        return gameObject.GetComponent<T>();
    }
    
    private static T AddOrGetWithTag<T>(string tag) where T : Component
    {
        var gameObject = GameObject.FindWithTag(tag);
        if (gameObject == null) gameObject = new GameObject { tag = tag };
        
        var component = gameObject.GetComponent<T>();
        if (component == null) component = gameObject.AddComponent<T>();
        
        return component;
    }
}