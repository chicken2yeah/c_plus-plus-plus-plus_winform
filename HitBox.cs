using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace inVoid
{
    public class HitBox // aabb형식(Axis-Aligned Bounding Box)(축 정렬 충돌박스) 히트박스 시스템, 히트박스 형식 중 가장 기본적인 형식
    {
        private int x, y, width, height;
        public HitBox(int x, int y, int width, int height)
        {
            this.x = x;
            this.y = y;
            this.width = width;
            this.height = height;
        }


        public int GetX() // 캡슐화 작업
        {
            return this.x;
        }
        public int GetY()
        {
            return this.y;
        }
        public int GetWidth()
        {
            return this.width;
        }
        public int GetHeight()
        {
            return this.height;
        }
        public void SetX(int x)
        {
            this.x = x;
        }
        public void SetY(int y)
        {
            this.y = y;
        }
        public void SetWidth(int width)
        {
            this.width = width;
        }
        public void SetHeight(int height)
        {
            this.height = height;
        }


        public void SetLocation(int x, int y) // 게터세터 응용
        {
            this.x = x;
            this.y = y;
        }
        public void SetSize(int width, int height)
        {
            this.width = width;
            this.height = height;
        }
        public void SetBounds(int x, int y, int width, int height)
        {
            this.x = x;
            this.y = y;
            this.width = width;
            this.height = height;
        }


        public Boolean otherXIn(HitBox otherHitBox)
        {
            if (this.x <= otherHitBox.GetX() && (this.x + this.width) >= otherHitBox.GetX()) // 상대 히트박스의 최소 x값이 자신의 히트박스에 최소x값, 최대x값 사이에 있는지 판별
            {
                return true;
            }
            if (this.x <= (otherHitBox.GetX() + otherHitBox.GetWidth()) && (this.x + this.width) >= (otherHitBox.GetX() + otherHitBox.GetWidth())) // 상대 히트박스의 최대 x값이 자신의 히트박스에 최소x값, 최대x값 사이에 있는지 판별
            {
                return true;
            }
            if (otherHitBox.GetX() <= this.x && (otherHitBox.GetX() + otherHitBox.GetWidth()) >= this.x)// 거꾸로
            {
                return true;
            }
            if ((otherHitBox.GetX() + otherHitBox.GetWidth()) <= this.x && (otherHitBox.GetX() + otherHitBox.GetWidth()) >= (this.x + this.width))
            {
                return true;
            }
            return false;
        }
        public Boolean otherYIn(HitBox otherHitBox)
        {
            if (this.y <= otherHitBox.GetY() && (this.y + this.height) >= otherHitBox.GetY()) // otherXIn에 y축 버전
            {
                return true;
            }
            if (this.y <= (otherHitBox.GetY() + otherHitBox.GetHeight()) && (this.y + this.height) >= (otherHitBox.y + otherHitBox.GetHeight()))
            {
                return true;
            }
            if (otherHitBox.GetY() <= this.y && otherHitBox.GetY() >= (this.y + this.height))
            {
                return true;
            }
            if ((otherHitBox.GetY() + otherHitBox.GetHeight()) <= this.y && (otherHitBox.y + otherHitBox.GetHeight()) >= (this.y + this.height))
            {
                return true;
            }
            return false;
        }
        public Boolean HitCheck(HitBox otherHitBox) // otherXIn과 otherYIn이 동시에 만족될 경우, 두 히트박스간에 충돌로 간주한다. 
        {
            if (this.otherXIn(otherHitBox) && this.otherYIn(otherHitBox))
            {
                return true;
            }
            return false;
        }


        public Boolean MouseHitX()
        {
            if (this.x <= Form1.mouseX && Form1.mouseX <= (this.x + this.width))
            {
                return true;
            }
            return false;
        }
        public Boolean MouseHitY()
        {
            if (this.y <= Form1.mouseY && Form1.mouseY <= (this.y + this.height))
            {
                return true;
            }
            return false;
        }
        public Boolean MouseHit()
        {
            if (MouseHitX() && MouseHitY())
            {
                return true;
            }
            return false;
        }
    }
}
