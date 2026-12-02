using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


public interface ISelectGameView : IGenericView
{
    void UpdateGameList(GameInfo gameInfo);
    void LoadNextScene();
}

