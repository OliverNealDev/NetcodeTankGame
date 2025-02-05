using UnityEngine;

public class ClientTankConfiguration : MonoBehaviour
{
    public static ClientTankConfiguration instance;
    
    public enum turretConfiguration {Pinpint, Alternator, Tesla}
    public turretConfiguration clientTurretConfiguration;
    public enum hullConfiguration {Feather, Bear, Titan}
    public hullConfiguration clientHullConfiguration;
    
    public turretConfiguration defaultTurretConfiguration;
    public hullConfiguration defaultHullConfiguration;

    void Awake()
    {
        instance = this;
    }
    void Start()
    {
        clientTurretConfiguration = defaultTurretConfiguration;
        clientHullConfiguration = defaultHullConfiguration;
    }

    public void ChangeTurretConfiguration(turretConfiguration newConfiguration)
    {
        clientTurretConfiguration = newConfiguration;
    }

    public void ChangeHullConfiguration(hullConfiguration newConfiguration)
    {
        clientHullConfiguration = newConfiguration;
    }
}
