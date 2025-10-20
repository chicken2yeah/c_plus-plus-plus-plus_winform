using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace inVoid
{
    public class Player
    {
        public static int hp = 100, playerX = 620, playerY = 270, playerWidth = 80*2, playerheight = 80*3;
        public static bool flipToLeft = false;

        bool hang = false;

        private int animation = 0, beforeAnimation = 0;

        public static HitBox playerHitbox, playerBodyHitBox;// 첫번째 히트박스를 바닥 충돌 계산에 써버려서 몸체 히트박스를 따로 만든다. 

        Image playerImg;

        int jumpPower = 25, jumpValue = 25, gravity = 2, speed = 30;

        public enum animationValue:int
        {
            idle = 0,
            running = 1,
            jump = 2,
            attact = 3,
            hang = 4,
        }

        public Player()
        {
            playerHitbox = new HitBox(playerX, playerY + ((playerheight/5)*4), playerWidth, playerheight/5); // 바닥충돌을 감지하기위한 히트박스
            playerBodyHitBox = new HitBox(playerX, playerY, playerWidth, playerheight);// 플래이어의 몸체 히트박스

            hp = 100;
            playerX = 620;
            playerY = 270;
            playerWidth = 80 * 2;
            playerheight = 80 * 3;
            jumpValue = jumpPower;
            speed = 30;
        }
        public bool playerOnFloor()
        {
            foreach (HitBox a in Form1.mapFloor)
            {
                if (playerHitbox.HitCheck(a))
                {
                    return true;
                }
            }
            return false;
        }
        public void playerOnFloor(ref HitBox HB)
        {
            foreach (HitBox a in Form1.mapFloor)
            {
                if (playerHitbox.HitCheck(a))
                {
                    HB = a;
                    break;
                }
            }
        }

        public void playerMove() // 놀랍게도, 플래이어 이동로직은 플래이어를 움직이지않고 맵을 움직인다.
        {
            bool[] playerMoveValue = Form1.GetMoveValue();


            if (playerMoveValue[(int)Form1.MoveValue.jump]) // 점프를 고민하던 도중 감속 로직을 넣으면 더 부드러울 거 같다고 생각 하여 점프시 y축에 속도가 점진적으로 감쇠된다.
                                                            // 요약 (점프에 중력값에 따른 감속이 적용됨)
            {
                Form1.moveMapY += jumpValue;
                jumpValue -= gravity;
            }

            if (playerOnFloor()&&jumpValue != jumpPower-gravity)
            {
                HitBox theFloor = null;
                playerOnFloor(ref theFloor);
                Form1.SetMoveValue(Form1.MoveValue.jump, false);
                jumpValue = jumpPower;
                int fix = playerHitbox.GetY() + playerHitbox.GetHeight() - theFloor.GetY();// 플래이어가 바닥에 충돌할경우 바닥에 박히지 않도록 하는 코드이다.
                                                                                           // + 그냥 바닥에 닿기만 해도 위로 올려 보낸다.
                Form1.moveMapY += fix;
            }


            if (playerOnFloor() == false && playerMoveValue[(int)Form1.MoveValue.jump] == false) // 점프를 하지 않고 낙하하면 플래이어가 점프 하진 않았지만 점프 상태로 만든다.
                                                                                 // 물론 점프값을 0으로 만들어서 상태만 점프지 실질적으로 점프되진 않게 만든다.
                                                                                 // 이렇게하면 공중에서 점프하는 걸 막을 뿐더러, 만들어둔 가속 로직을 이용할 수 있다.
            {
                jumpValue = 0;
                Form1.SetMoveValue(Form1.MoveValue.jump,true);
            }


            if (playerMoveValue[(int)Form1.MoveValue.right] && playerMoveValue[(int)Form1.MoveValue.left] == false)
            {
                flipToLeft = false;
                Form1.moveMapX += speed;
            }
            if (playerMoveValue[(int)Form1.MoveValue.left] && playerMoveValue[(int)Form1.MoveValue.right] == false)
            {
                flipToLeft = true;
                Form1.moveMapX -= speed;
            }
        }

        public void setPlayerImg()
        {
            bool[] playerMoveValue = Form1.GetMoveValue();
            if (playerMoveValue[(int)Form1.MoveValue.jump])
            {
                animation = (int)animationValue.jump;
            }
            else if(hang == false)
            {
                // "오른쪽으로" 또는 "왼쪽으로" 라는 명령은 정상적으로 받아들이고 "오른쪽으로가면서 왼쪽으로 가" 같은 명령어는 거부 한다.
                if ((playerMoveValue[(int)Form1.MoveValue.right] || playerMoveValue[(int)Form1.MoveValue.left]) && !(playerMoveValue[(int)Form1.MoveValue.right] && playerMoveValue[(int)Form1.MoveValue.left]))
                {
                    animation = (int)animationValue.running;
                }
            }
            else
            {
                animation = (int)animationValue.hang;
            }

            beforeAnimation = animation;
        }

        public Image getPlayerImg()
        {
            playerImg = Properties.Resources.test_2to3G;
            if (flipToLeft)
            {
                playerImg.RotateFlip(RotateFlipType.RotateNoneFlipX);
            }
            return playerImg;
        }
    }
}
