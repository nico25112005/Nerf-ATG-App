using Game.Enums;
using System.Collections.Generic;
using System.Xml.Serialization;

public interface IUpgradeView : IGenericView
{
    void UpdateCoins(byte coins);
    void UpdateUpgrades(Dictionary<UpgradeType, byte> upgrades);

}