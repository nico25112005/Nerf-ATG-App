using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


public interface IMenuView : IGenericView
{
    void UpdateBlasterList(List<string> blasters);
    void LoadNextScene();
}

