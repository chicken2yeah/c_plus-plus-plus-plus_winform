using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace inVoid
{
    public class DoubleBuffer : Panel
    {
        public DoubleBuffer()
        {
            this.SetStyle(ControlStyles.OptimizedDoubleBuffer,true); // 더블 버퍼 활성화
            this.SetStyle(ControlStyles.UserPaint, true); // all painting wm paint를 쓰기위한 준비
            this.SetStyle(ControlStyles.AllPaintingInWmPaint, true); // 아직 까지 잘 이해되진 않지만, 깜빡임을 줄일수 있다기에 넣어줌
            this.UpdateStyles();
        }
    }
}
