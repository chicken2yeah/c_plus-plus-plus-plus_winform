using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace inVoid
{
    public class DoorToNext
    {
        public HitBox door;
        int frame = 0,x,y;
        public DoorToNext(int x, int y) {
            door = new HitBox(x,y,200,300);
            this.x = x;
            this.y = y;
        }

        public void doorFrame(Graphics graphics)
        {
            graphics.FillRectangle(new SolidBrush(Color.Black), x,y,200,300);
            graphics.DrawRectangle(new Pen(Color.LightGray, 10), x,y-frame,200,150);
            graphics.DrawRectangle(new Pen(Color.LightGray, 10), x+100+frame, y, 100, 300);
            graphics.DrawRectangle(new Pen(Color.LightGray, 10), x, y+150+frame, 200, 150);
            graphics.DrawRectangle(new Pen(Color.LightGray, 10), x-frame, y, 100, 300);
            
            if (door.HitCheck(Player.playerBodyHitBox) && frame<20)
            {
                frame++;
            }
            else if(frame > 0)
            {
                frame--;
            }
        }

        public void resetDoor(int x, int y)
        {
            this.x = x;
            this.y = y;
            door.SetLocation(x, y);
        }
    }
}
