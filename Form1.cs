using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Forms;
using System.Media;
//using WMPLib;
using NAudio.Wave;
using System.IO;
using System.Drawing.Text;
using System.Runtime.InteropServices;
using static inVoid.Form1;
using System.Linq.Expressions;

namespace inVoid
{
    //편안하게 화면비율 중 하나인 1440 1080 으로 할려 했지만, 너무 커서 1440 900 으로 변경
    //코드를 쓸때, 첫글자를 안맞춘 이유는... 코드를 짜는 사람이 나밖에 없기 때문에 그냥 기분따라 쓴것이다.
    public partial class Form1 : Form
    {
        // 게임을 굴러가게하는 변수들이다.
        public static HitBox[] mapFloor = { };
        public static Player player = new Player();
        public static int mouseX = 0, mouseY = 0, stagIendex = 0, changeStage = 0, mouseOnOff = 0, moveMapX = 0, moveMapY = 0, mapSizeX = 0, mapSizeY = 0;
        public static bool devShow = false, setShow = false, mousePressed = false, blackEffect = false, seeblackEffect = false, mapEffect = false;
        public static double deltaTime = DeltaTime(); // 델타타임을 지속해서 호출하면 이동이 매끄럽지 않으므로 일정시간마다 호출해서 쓰기로 했다.
        public DoorToNext theDoor = new DoorToNext(0,0);
        int blackAlpha = 0, seeblackAlpha = 0, devX = -720, devY = 225, setX = -600, setY = 225;
        int informX = -300, informY = -120;

        int[] randMapEffectX = { 0,0,0,0,0,0,0,0,0,0};
        int[] mapEffectX = { 0, 0, 0, 0, 0,0,0,0,0,0};
        int[] randMapEffectY = {0, 0, 0, 0, 0, 0, 0, 0, 0, 0 };
        int[] mapEffectY = {0, 0, 0, 0, 0, 0, 0, 0, 0, 0 };
        int[] mapEffectWidth = {0, 0, 0, 0, 0, 0, 0, 0, 0, 0 };
        int[] mapEffectHeight = {0, 0, 0, 0, 0, 0, 0, 0, 0, 0 };
        int[] mapEffectAlpha = {0, 0, 0, 0, 0, 0, 0, 0, 0, 0 };


        public static PrivateFontCollection fonts = new PrivateFontCollection(); // 적용할 폰트 모음


        private static bool[] moveValue = {false,false,false,false,false}; // 플래이어 이동을 위한 전용 변수이다
        public enum MoveValue:int // 열거형을 통해 더욱 쉽게 접근할 수 있다
        {
            left = 0,
            right = 1,
            down = 2,
            up = 3,
            jump = 4
        }
        public static void SetMoveValue(MoveValue theMoveValue, bool setValue)
        {
            moveValue[(int)theMoveValue] = setValue;
        }
        public static bool GetMoveValue(MoveValue theMoveValue)
        {
            return moveValue[(int)theMoveValue];
        }
        public static bool[] GetMoveValue()
        {
            return moveValue;
        }


        public void addFont(byte[] resource) // 리소스에 폰트를 메모리에서 직접 끄집어 내온다.
        {
            IntPtr ptr = Marshal.AllocCoTaskMem(resource.Length);
            Marshal.Copy(resource, 0, ptr, resource.Length); // 마샬링( https://velog.io/@wlsrhkd4023/CS-%EB%A7%88%EC%83%AC%EB%A7%81Marshalling );
            fonts.AddMemoryFont(ptr, resource.Length);
        }

        public Form1()
        {
            this.BackColor = Color.White;
            this.KeyPreview = true; // 키값 받기 허용
            addFont(Properties.Resources.DOSMyungjo);
            addFont(Properties.Resources.Ycomputer);
            addFont(Properties.Resources.KCC_Ganpan);
            addFont(Properties.Resources.BMEuljiro10yearslater);
            InitializeComponent();
        }

        public enum FontName:int // 폰트 정리
        {
            DOSMyungjo = 0,
            Ycomputer = 1,
            KCC_Ganpan = 2,
            BMEuljiro10yearslater = 3
        }

        // 폰트 저작권 정보
        // 1. https://github.com/hurss/fonts
        // 2. https://www.yspotlight.co.kr/brand/font?tabNo=3
        // 3. https://gongu.copyright.or.kr/gongu/wrt/wrt/view.do?wrtSn=13333397&menuNo=200023
        // 4. http://www.woowahan.com/license.html?keepThis=true&TB_iframe=true&height=620&width=659&modal=true

        // 여기나오는 모든 음악은 우리의 킹갓제너럴"픽사베이"를 출처로 합니다. (우린 그저 픽사베이를 숭배 해야합니다)
        // 브금 저작권 정보
        // 1. Music by <a href="https://pixabay.com/ko/users/prazkhanal-24653570/?utm_source=link-attribution&utm_medium=referral&utm_campaign=music&utm_content=20928">Praz Khanal</a> from <a href="https://pixabay.com//?utm_source=link-attribution&utm_medium=referral&utm_campaign=music&utm_content=20928">Pixabay</a>
        // 2. Music by <a href="https://pixabay.com/ko/users/grand_project-19033897/?utm_source=link-attribution&utm_medium=referral&utm_campaign=music&utm_content=192837">Grand_Project</a> from <a href="https://pixabay.com//?utm_source=link-attribution&utm_medium=referral&utm_campaign=music&utm_content=192837">Pixabay</a>
        // 3. Music by <a href="https://pixabay.com/ko/users/lexin_music-28841948/?utm_source=link-attribution&utm_medium=referral&utm_campaign=music&utm_content=121842">Aleksey Chistilin</a> from <a href="https://pixabay.com//?utm_source=link-attribution&utm_medium=referral&utm_campaign=music&utm_content=121842">Pixabay</a>
        // 4. Music by <a href="https://pixabay.com/ko/users/ashot-danielyan-composer-27049680/?utm_source=link-attribution&utm_medium=referral&utm_campaign=music&utm_content=114064">Ashot Danielyan</a> from <a href="https://pixabay.com//?utm_source=link-attribution&utm_medium=referral&utm_campaign=music&utm_content=114064">Pixabay</a>
        // 5. Music by <a href="https://pixabay.com/ko/users/grand_project-19033897/?utm_source=link-attribution&utm_medium=referral&utm_campaign=music&utm_content=202368">Grand_Project</a> from <a href="https://pixabay.com//?utm_source=link-attribution&utm_medium=referral&utm_campaign=music&utm_content=202368">Pixabay</a>
        // 6. Music by <a href="https://pixabay.com/ko/users/welc0meи0-12042425/?utm_source=link-attribution&utm_medium=referral&utm_campaign=music&utm_content=155648">WELC0MEИ0</a> from <a href="https://pixabay.com/music//?utm_source=link-attribution&utm_medium=referral&utm_campaign=music&utm_content=155648">Pixabay</a>

        // 효과음 저작권 정보
        // 1. Sound Effect by <a href="https://pixabay.com/ko/users/sergequadrado-24990007/?utm_source=link-attribution&utm_medium=referral&utm_campaign=music&utm_content=113128">Sergei Chetvertnykh</a> from <a href="https://pixabay.com/sound-effects//?utm_source=link-attribution&utm_medium=referral&utm_campaign=music&utm_content=113128">Pixabay</a>
        // 2. Sound Effect by <a href="https://pixabay.com/ko/users/floraphonic-38928062/?utm_source=link-attribution&utm_medium=referral&utm_campaign=music&utm_content=188119">floraphonic</a> from <a href="https://pixabay.com//?utm_source=link-attribution&utm_medium=referral&utm_campaign=music&utm_content=188119">Pixabay</a>

        private void Form1_Load(object sender, EventArgs e)
        {
            for (int a = 0; a < randMapEffectX.Length ;a++)
            {
                Random random = new Random();
                randMapEffectX[a] = random.Next(500,3000);
                randMapEffectY[a] = random.Next(500,1000);
                mapEffectY[a] = randMapEffectY[a];
                mapEffectX[a] = randMapEffectX[a];
            }
            Thread mainThread = new Thread(() => {
                int resetDelta = 0;
                while (true)
                {
                    try
                    {
                        if (resetDelta >= 1000) // 약 10000번의 프레임이 제공되면 델타타임을 재계산한다.
                        {
                            resetDelta = 0;
                            deltaTime = DeltaTime();
                        }
                        else
                        {
                            resetDelta += 1;
                        }
                        this.Refresh();
                        Thread.Sleep(10); // 1초당 최대 100번의 프레임을 제공한다. (초당 이동속도를 계산할때 기준을 둘수있다.)
                        
                    }
                    catch(Exception ex)
                    {
                        Console.WriteLine("혹시나 이것을 보신다면 당신은 위기입니다! by mainThread"); // inVoid의 속성을 콘솔 어플리케이션 형태로 바꿀경우, 에러영역을 표시한다.
                        Console.WriteLine(ex.ToString());
                    }
                }
            });
            Thread musicBox = new Thread(() => { // 스테이지에 따라 자동으로 배경음악을 깔아주는 장치
                WaveOut musicPlayer = new WaveOut();
                int musicIndex = -1;
                while (true)
                {
                    try
                    {
                        if (stagIendex == 0)
                        {
                            if (musicIndex != 0)
                            {
                                musicIndex = 0;
                                if (musicPlayer.PlaybackState == PlaybackState.Playing)
                                {
                                    musicPlayer.Stop();
                                }

                            }

                            if (musicPlayer.PlaybackState == PlaybackState.Stopped)
                            {
                                MemoryStream file = new MemoryStream(Properties.Resources.warrior_30sec_intro_192837); // 리소스에 있는 mp3불러오기
                                Mp3FileReader mp3 = new Mp3FileReader(file);
                                musicPlayer.Init(mp3); // 넣어주기
                                musicPlayer.Play();
                            }
                        }
                        else if (stagIendex == 1)
                        {
                            if (musicIndex != 1)
                            {
                                musicIndex = 1;
                                if (musicPlayer.PlaybackState == PlaybackState.Playing)
                                {
                                    musicPlayer.Stop();
                                }

                            }

                            if (musicPlayer.PlaybackState == PlaybackState.Stopped)
                            {
                                MemoryStream file = new MemoryStream(Properties.Resources.mysterious_celesta_114064); // 리소스에 있는 mp3불러오기
                                Mp3FileReader mp3 = new Mp3FileReader(file);
                                musicPlayer.Init(mp3); // 넣어주기
                                musicPlayer.Play();
                            }
                        }
                        else if (stagIendex == 2)
                        {
                            if (musicIndex != 2)
                            {
                                musicIndex = 2;
                                if (musicPlayer.PlaybackState == PlaybackState.Playing)
                                {
                                    musicPlayer.Stop();
                                }

                            }

                            if (musicPlayer.PlaybackState == PlaybackState.Stopped)
                            {
                                MemoryStream file = new MemoryStream(Properties.Resources.space_ambient_sci_fi_121842); // 리소스에 있는 mp3불러오기
                                Mp3FileReader mp3 = new Mp3FileReader(file);
                                musicPlayer.Init(mp3); // 넣어주기
                                musicPlayer.Play();
                            }
                        }

                        if (stagIendex == 4444)
                        {
                            if (musicIndex != 4444)
                            {
                                musicIndex = 4444;
                                if (musicPlayer.PlaybackState == PlaybackState.Playing)
                                {
                                    musicPlayer.Stop();
                                }

                            }

                            if (musicPlayer.PlaybackState == PlaybackState.Stopped)
                            {
                                MemoryStream file = new MemoryStream(Properties.Resources._221106_piano_dark_mystery_lo_fi_horror_record_noise_155648); // 리소스에 있는 mp3불러오기
                                Mp3FileReader mp3 = new Mp3FileReader(file);
                                musicPlayer.Init(mp3); // 넣어주기
                                musicPlayer.Play();
                            }
                        }
                        if (changeStage != 0)
                        {
                            musicPlayer.Stop();
                        }
                    }
                    catch(Exception ex)
                    {
                        Console.WriteLine("혹시나 이것을 보신다면 당신은 위기입니다! by musicBox"); // inVoid의 속성을 콘솔 어플리케이션 형태로 바꿀경우, 에러영역을 표시한다.
                        Console.WriteLine(ex.ToString());
                    }
                }
            });
            musicBox.IsBackground = true;
            mainThread.IsBackground = true;
            musicBox.Start();
            mainThread.Start();
        }
        
        /*
            ★이 소스코드를 보는 사람을 위한 이스터에그★
            stageIndex => stagIendex 
         */

        public void effectSound(byte[] resource)
        {
            new Thread(() => {
                MemoryStream file = new MemoryStream(resource);
                Mp3FileReader mp3 = new Mp3FileReader(file);
                WaveOut waveOut = new WaveOut();
                waveOut.Init(mp3);
                waveOut.Play();
                while (waveOut.PlaybackState == PlaybackState.Playing)
                {
                    Thread.Sleep(30);
                }
                waveOut.Dispose();
                file.Dispose();
                mp3.Dispose();
            }).Start();
        }

        void showControlPanel(Graphics graphics) // 컨트롤 판넬
        {
            if (moveValue[(int)(MoveValue.up)])
            {
                if (informX < 0)
                {
                    informX += 30;
                    informY += 12;
                }
            }
            else
            {
                if (informX > -300)
                {
                    informX -= 30;
                    informY -= 12;
                }
            }
            graphics.DrawImage(Properties.Resources.inform, informX, informY, 300, 120);
            graphics.DrawString("HP", new Font(fonts.Families[(int)(FontName.KCC_Ganpan)], 15), new SolidBrush(Color.DarkRed), informX + 15, informY + 15);
            graphics.DrawLine(new Pen(Color.DarkRed, 15), informX + 55, informY + 25, informX + 55 + (Player.hp * 2), informY + 25);
            graphics.DrawImage(Properties.Resources.controlPanel, 0, 0, 1440, 900);
            if (GetMoveValue(MoveValue.right))
            {
                graphics.DrawImage(Properties.Resources.rightClick, 1300, 780, 70, 70);
            }
            else
            {
                graphics.DrawImage(Properties.Resources.right, 1300, 780, 70, 70);
            }

            if (GetMoveValue(MoveValue.down))
            {
                graphics.DrawImage(Properties.Resources.downClick, 1220, 780, 70, 70);
            }
            else
            {
                graphics.DrawImage(Properties.Resources.down, 1220, 780, 70, 70);
            }

            if (GetMoveValue(MoveValue.left))
            {
                graphics.DrawImage(Properties.Resources.leftClick, 1140, 780, 70, 70);
            }
            else
            {
                graphics.DrawImage(Properties.Resources.left, 1140, 780, 70, 70);
            }

            if (GetMoveValue(MoveValue.up))
            {
                graphics.DrawImage(Properties.Resources.upClick, 1220, 700, 70, 70);
            }
            else
            {
                graphics.DrawImage(Properties.Resources.up, 1220, 700, 70, 70);
            }

            if (GetMoveValue(MoveValue.jump))
            {
                graphics.DrawImage(Properties.Resources.spaceClick, 900, 780, 210, 70);
            }
            else
            {
                graphics.DrawImage(Properties.Resources.space, 900, 780, 210, 70);
            }
        }

        void showMapFloor(Graphics graphics)
        {
            foreach (HitBox hb in mapFloor)
            {
                graphics.DrawRectangle(new Pen(Color.Black, 10), hb.GetX(), hb.GetY(), hb.GetWidth(), hb.GetHeight());
            }
        }

        int storyIndex = 0;
        private void panel1_Paint(object sender, PaintEventArgs e) // (이 소스코드에서)그래픽의 메인이다.
        {
            Graphics graphics = e.Graphics;
            Random random = new Random();
            graphics.TextRenderingHint = TextRenderingHint.AntiAlias; // 텍스트를 부드럽게 출력(계단현상등의 방지)

            //맵효과 (맵 뒤에서 떠다니는 회색사각형 덩어리) (시각적으로 지루함을 덜 느끼게 하는 장치이다.)
            if (mapEffect)
            {
                for (int a = 0 ; a<randMapEffectX.Length ; a++)
                {
                    if ((mapEffectX[a] > randMapEffectX[a] ? mapEffectX[a] - randMapEffectX[a] : randMapEffectX[a] - mapEffectX[a]) < 20)
                    {
                        randMapEffectX[a] = random.Next(100, mapSizeX-100>100?mapSizeX-100:1440);
                    }
                    if ((mapEffectY[a] > randMapEffectY[a] ? mapEffectY[a] - randMapEffectY[a] : randMapEffectY[a] - mapEffectY[a]) < 20)
                    {
                        randMapEffectY[a] = random.Next(30, mapSizeY-30>30?mapSizeY-30:900);
                    }

                    if (random.Next(0,4) == 1)
                    {
                        if (mapEffectX[a] < randMapEffectX[a])
                        {
                            mapEffectX[a] += (int)(10*deltaTime);
                        }
                        else
                        {
                            mapEffectX[a] -= (int)(10*deltaTime);
                        }
                    }
                    else
                    {
                        if (mapEffectY[a] < randMapEffectY[a])
                        {
                            mapEffectY[a] += (int)(5*deltaTime);
                        }
                        else
                        {
                            mapEffectY[a] -= (int)(5*deltaTime);
                        }
                    }
                    int alp;
                    mapEffectAlpha[a] += random.Next(1, 10);
                    if (mapEffectAlpha[a] > 510)
                    {
                        mapEffectAlpha[a] = 0;
                        mapEffectWidth[a] = random.Next(100, 400);
                        mapEffectHeight[a] = random.Next(100, 500);
                    }
                    if (mapEffectAlpha[a] > 255)
                    {
                        alp = 510 - mapEffectAlpha[a];
                    }
                    else
                    {
                        alp = mapEffectAlpha[a];
                    }

                    graphics.DrawRectangle(new Pen(Color.FromArgb(alp, Color.DarkGray), 5), mapEffectX[a] - moveMapX, mapEffectY[a] + moveMapY, mapEffectWidth[a], mapEffectHeight[a]);
                }
            }

            // 0 : 시작화면
            if (stagIendex == 0)
            {
                storyIndex = 0;
                int mainButtonsX = 1100, mainButtonsWidth = 250, mainButtonsHeight = 125;
                HitBox startButton = new HitBox(mainButtonsX, 400, mainButtonsWidth, mainButtonsHeight);
                HitBox setButton = new HitBox(mainButtonsX, 550, mainButtonsWidth, mainButtonsHeight);
                HitBox devButton = new HitBox(mainButtonsX, 700, mainButtonsWidth, mainButtonsHeight);
                graphics.DrawImage(Properties.Resources.back0, 0,0,1440,900);
                graphics.FillRectangle(new SolidBrush(Color.FromArgb(seeblackAlpha, Color.Black)), new Rectangle(0, 0, 1440, 900));
                if (startButton.MouseHit())
                {
                    graphics.DrawImage(Properties.Resources.startButton_hover, mainButtonsX, 400, mainButtonsWidth, mainButtonsHeight);
                    if (mousePressed)
                    {
                        blackEffect = true;
                        changeStage = 1;
                    }
                }
                else
                {
                    graphics.DrawImage(Properties.Resources.startButton, mainButtonsX, 400, mainButtonsWidth, mainButtonsHeight);
                }

                if (setButton.MouseHit())
                {
                    graphics.DrawImage(Properties.Resources.setButton_hover, mainButtonsX, 550, mainButtonsWidth, mainButtonsHeight);
                    if (mousePressed)
                    {
                        mouseOnOff++;
                        if (mouseOnOff == 1 && devShow == false)
                        {
                            if (setShow)
                            {
                                seeblackEffect = false;
                                effectSound(Properties.Resources.scratching_metal_4_188119);
                                setShow = false;
                            }
                            else
                            {
                                seeblackEffect = true;
                                effectSound(Properties.Resources.scratching_metal_4_188119);
                                setShow = true;
                            }

                        }
                    }
                    else
                    {
                        mouseOnOff = 0;
                    }
                }
                else
                {
                    graphics.DrawImage(Properties.Resources.setButton, mainButtonsX, 550, mainButtonsWidth, mainButtonsHeight);
                }

                if (devButton.MouseHit())
                {
                    graphics.DrawImage(Properties.Resources.devButton_hover, mainButtonsX, 700, mainButtonsWidth, mainButtonsHeight);
                    if (mousePressed)
                    {
                        mouseOnOff++;
                        if (mouseOnOff == 1 && setShow == false)
                        {
                            if (devShow)
                            {
                                seeblackEffect = false;
                                devShow = false;
                            }
                            else
                            {
                                seeblackEffect = true;
                                effectSound(Properties.Resources.wow_113128);
                                devShow = true;
                            }
                            
                        }
                    }
                    else
                    {
                        mouseOnOff = 0;
                    }
                }
                else
                {
                    graphics.DrawImage(Properties.Resources.devButton, mainButtonsX, 700, mainButtonsWidth, mainButtonsHeight);
                }

                if (devShow)
                {
                    devX += (int)(100*deltaTime);
                    if (devX > 80)
                    {
                        devX = 80;
                    }
                }
                else
                {
                    devX -= (int)(100*deltaTime);
                    if (devX < -720)
                    {
                        devX = -720;
                    }
                }

                if (setShow)
                {
                    setX += (int)(30*deltaTime);
                    if (setX > 80)
                    {
                        setX = 80;
                    }
                }
                else
                {
                    setX -= (int)(30*deltaTime);
                    if (setX < -600)
                    {
                        setX = -600;
                    }
                }
                graphics.DrawImage(Properties.Resources.CHICKEN2YEAH, devX,devY,720,450);
                graphics.DrawImage(Properties.Resources.settingPanel, setX,setY,600,400);
            }
            // 1 : 게임배경 설명화면
            if (stagIendex == 1)
            {
                storyIndex += 1;
                HitBox skipButton = new HitBox(1100, 20, 170, 70);
                graphics.FillRectangle(new SolidBrush(Color.Black),new Rectangle(0,0,1440,900));

                if (skipButton.MouseHit())
                {
                    graphics.DrawString("SKIP", new Font(fonts.Families[(int)FontName.KCC_Ganpan], 50), new SolidBrush(Color.White), 1100, 20);
                    if (mousePressed)
                    {
                        blackEffect = true;
                        changeStage = 2;
                    }
                }
                else
                {
                    graphics.DrawString("SKIP", new Font(fonts.Families[(int)FontName.KCC_Ganpan], 50), new SolidBrush(Color.Gray), 1100, 20);
                }

                graphics.DrawString("불과 50년전,", new Font(fonts.Families[(int)FontName.KCC_Ganpan], 40), new SolidBrush(Color.Gray), 100, 850-(storyIndex/2));
                graphics.DrawString("세상에는 인류와 마족이 있었다.", new Font(fonts.Families[(int)FontName.KCC_Ganpan], 40), new SolidBrush(Color.Gray), 100, 950 - (storyIndex / 2));
                graphics.DrawString("마족은 언제나 사람들을 위협하였고,", new Font(fonts.Families[(int)FontName.KCC_Ganpan], 40), new SolidBrush(Color.Gray), 100, 1050 - (storyIndex / 2));
                graphics.DrawString("사람들은 언제나 불안해하였다.", new Font(fonts.Families[(int)FontName.KCC_Ganpan], 40), new SolidBrush(Color.Gray), 100, 1150 - (storyIndex / 2));

                graphics.DrawString("사람들은 용사를 보내서", new Font(fonts.Families[(int)FontName.KCC_Ganpan], 40), new SolidBrush(Color.Gray), 100, 1350 - (storyIndex / 2));
                graphics.DrawString("마족을 없애기 위해 노력했다.", new Font(fonts.Families[(int)FontName.KCC_Ganpan], 40), new SolidBrush(Color.Gray), 100, 1450 - (storyIndex / 2));

                graphics.DrawString("그리고 마침내", new Font(fonts.Families[(int)FontName.KCC_Ganpan], 40), new SolidBrush(Color.Gray), 100, 1650 - (storyIndex / 2));
                graphics.DrawString("마지막 용사는 마왕을 처치했다", new Font(fonts.Families[(int)FontName.KCC_Ganpan], 40), new SolidBrush(Color.Gray), 100, 1750 - (storyIndex / 2));

                graphics.DrawString("마왕은 죽어가며 유언을 남겼다.", new Font(fonts.Families[(int)FontName.KCC_Ganpan], 40), new SolidBrush(Color.Gray), 100, 1950 - (storyIndex / 2));

                graphics.DrawString("'수년내로, 너희를 !@#$%$#@'", new Font(fonts.Families[(int)FontName.KCC_Ganpan], 40), new SolidBrush(Color.DarkRed), 100, 2150 - (storyIndex / 2));

                graphics.DrawString("당최 뜻을 알 수 없는 말이였다.", new Font(fonts.Families[(int)FontName.KCC_Ganpan], 40), new SolidBrush(Color.Gray), 100, 2350 - (storyIndex / 2));

                graphics.DrawString("그렇게 현재로 돌아와서,", new Font(fonts.Families[(int)FontName.KCC_Ganpan], 40), new SolidBrush(Color.White), 100, 2550 - (storyIndex / 2));
                graphics.DrawString("마왕이 죽은지 50년이 되었다.", new Font(fonts.Families[(int)FontName.KCC_Ganpan], 40), new SolidBrush(Color.White), 100, 2650 - (storyIndex / 2));
                graphics.DrawString("사람들은 이날을 기념하였고,", new Font(fonts.Families[(int)FontName.KCC_Ganpan], 40), new SolidBrush(Color.White), 100, 2750 - (storyIndex / 2));
                graphics.DrawString("'구원의 날'이라는 이름을 새겼다.", new Font(fonts.Families[(int)FontName.KCC_Ganpan], 40), new SolidBrush(Color.White), 100, 2850 - (storyIndex / 2));

                graphics.DrawString("50번째 구원의 날을 기념하여,", new Font(fonts.Families[(int)FontName.KCC_Ganpan], 40), new SolidBrush(Color.White), 100, 3050 - (storyIndex / 2));
                graphics.DrawString("사람들은 마왕의 유산을 불태웠다.", new Font(fonts.Families[(int)FontName.KCC_Ganpan], 40), new SolidBrush(Color.White), 100, 3150 - (storyIndex / 2));

                graphics.DrawString("그렇게 유산이 잿빛으로 타들어가자,", new Font(fonts.Families[(int)FontName.KCC_Ganpan], 40), new SolidBrush(Color.White), 100, 3350 - (storyIndex / 2));
                graphics.DrawString("사람들은 춤을추며 기뻐하였다.", new Font(fonts.Families[(int)FontName.KCC_Ganpan], 40), new SolidBrush(Color.White), 100, 3450 - (storyIndex / 2));

                graphics.DrawString("그 순간,", new Font(fonts.Families[(int)FontName.KCC_Ganpan], 40), new SolidBrush(Color.DarkRed), 100, 3650 - (storyIndex / 2));
                graphics.DrawString("잿빛은 검은 형상을띄기 시작하고", new Font(fonts.Families[(int)FontName.KCC_Ganpan], 40), new SolidBrush(Color.DarkRed), 100, 3750 - (storyIndex / 2));
                graphics.DrawString("주변을 흑과 백으로 물들였다.", new Font(fonts.Families[(int)FontName.KCC_Ganpan], 40), new SolidBrush(Color.DarkRed), 100, 3850 - (storyIndex / 2));

                graphics.DrawString("나는 그 현장을 두눈으로 보았다.", new Font(fonts.Families[(int)FontName.KCC_Ganpan], 40), new SolidBrush(Color.White), 100, 4050 - (storyIndex / 2));
                graphics.DrawString("현장을 보자마자 도망쳤다.", new Font(fonts.Families[(int)FontName.KCC_Ganpan], 40), new SolidBrush(Color.White), 100, 4150 - (storyIndex / 2));

                graphics.DrawString("넘어지고, 일어나고, 도망쳤다.", new Font(fonts.Families[(int)FontName.KCC_Ganpan], 40), new SolidBrush(Color.White), 100, 4350 - (storyIndex / 2));

                graphics.DrawString("그리고 나는 살아있음을 실감하고", new Font(fonts.Families[(int)FontName.KCC_Ganpan], 40), new SolidBrush(Color.White), 100, 4550 - (storyIndex / 2));
                graphics.DrawString("안도의 한숨을 내쉬었다.", new Font(fonts.Families[(int)FontName.KCC_Ganpan], 40), new SolidBrush(Color.White), 100, 4650 - (storyIndex / 2));

                graphics.DrawString("그리고 뒤를 돌아보자", new Font(fonts.Families[(int)FontName.KCC_Ganpan], 40), new SolidBrush(Color.White), 100, 4850 - (storyIndex / 2));
                graphics.DrawString("한 생존자가 달려오고 있었다.", new Font(fonts.Families[(int)FontName.KCC_Ganpan], 40), new SolidBrush(Color.White), 100, 4950 - (storyIndex / 2));

                graphics.DrawString("그런데 그때,", new Font(fonts.Families[(int)FontName.KCC_Ganpan], 40), new SolidBrush(Color.White), 100, 5150 - (storyIndex / 2));
                graphics.DrawString("그 생존자의 뒤에서", new Font(fonts.Families[(int)FontName.KCC_Ganpan], 40), new SolidBrush(Color.White), 100, 5250 - (storyIndex / 2));
                graphics.DrawString("괴이한 형상이 나타났다.", new Font(fonts.Families[(int)FontName.KCC_Ganpan], 40), new SolidBrush(Color.White), 100, 5350 - (storyIndex / 2));

                graphics.DrawString("그 괴이한 형상은", new Font(fonts.Families[(int)FontName.KCC_Ganpan], 40), new SolidBrush(Color.White), 100, 5550 - (storyIndex / 2));
                graphics.DrawString("생존자를 가혹히 살해했다...", new Font(fonts.Families[(int)FontName.KCC_Ganpan], 40), new SolidBrush(Color.White), 100, 5650 - (storyIndex / 2));

                graphics.DrawString("나는 다시 앞을 돌아보았다.", new Font(fonts.Families[(int)FontName.KCC_Ganpan], 40), new SolidBrush(Color.White), 100, 5850 - (storyIndex / 2));
                graphics.DrawString("세상은 이미 흑과 백이다.", new Font(fonts.Families[(int)FontName.KCC_Ganpan], 40), new SolidBrush(Color.White), 100, 5950 - (storyIndex / 2));
                graphics.DrawString("더이상 도망갈곳은 없었다.", new Font(fonts.Families[(int)FontName.KCC_Ganpan], 40), new SolidBrush(Color.White), 100, 6050 - (storyIndex / 2));

                graphics.DrawString("꿈이라고 믿고싶었다.", new Font(fonts.Families[(int)FontName.KCC_Ganpan], 40), new SolidBrush(Color.White), 100, 6250 - (storyIndex / 2));
                graphics.DrawString("나는 몇시간이고 엎드려 울었다.", new Font(fonts.Families[(int)FontName.KCC_Ganpan], 40), new SolidBrush(Color.White), 100, 6350 - (storyIndex / 2));
                graphics.DrawString("아직도 생존자의 모습이", new Font(fonts.Families[(int)FontName.KCC_Ganpan], 40), new SolidBrush(Color.White), 100, 6450 - (storyIndex / 2));
                graphics.DrawString("뇌리에 스친다.", new Font(fonts.Families[(int)FontName.KCC_Ganpan], 40), new SolidBrush(Color.White), 100, 6550 - (storyIndex / 2));



                graphics.DrawString("이내, 정신을 차리고 생각했다.", new Font(fonts.Families[(int)FontName.KCC_Ganpan], 40), new SolidBrush(Color.White), 100, 6850 - (storyIndex / 2));



                graphics.DrawString("저항 없이는 죽음뿐이다.", new Font(fonts.Families[(int)FontName.KCC_Ganpan], 40), new SolidBrush(Color.White), 100, 7150 - (storyIndex / 2));



                graphics.DrawString("당신은 일어나 싸우기를 택하였다.", new Font(fonts.Families[(int)FontName.KCC_Ganpan], 40), new SolidBrush(Color.White), 100, 7450 - (storyIndex / 2));








                graphics.DrawRectangle(new Pen(Color.Gray, 3), 70, 200, 900, 600);
                graphics.DrawRectangle(new Pen(Color.Gray, 3), 1000, 200, 370, 600);
                graphics.DrawString("조작", new Font(fonts.Families[(int)FontName.DOSMyungjo], 30), new SolidBrush(Color.Gray), 1030, 230);
                graphics.DrawString("A,← : 좌측 이동", new Font(fonts.Families[(int)FontName.DOSMyungjo], 15), new SolidBrush(Color.Gray), 1100, 300);
                graphics.DrawString("D,→ : 우측 이동", new Font(fonts.Families[(int)FontName.DOSMyungjo], 15), new SolidBrush(Color.Gray), 1100, 370);
                graphics.DrawString("space: 점프", new Font(fonts.Families[(int)FontName.DOSMyungjo], 15), new SolidBrush(Color.Gray), 1100, 440);
                graphics.DrawString("S,↓ : 상호 작용", new Font(fonts.Families[(int)FontName.DOSMyungjo], 15), new SolidBrush(Color.Gray), 1100, 510);
                graphics.DrawString("W,↑ : 정보 보기", new Font(fonts.Families[(int)FontName.DOSMyungjo], 15), new SolidBrush(Color.Gray), 1100, 580);
                graphics.FillRectangle(new SolidBrush(Color.Black), 0, 803, 1440, 200);
                graphics.FillRectangle(new SolidBrush(Color.Black), 0, 0, 1100, 199);
            }
            // 2 : 첫 게임화면
            if (stagIendex == 2)
            {
                mapSizeX = 5000;
                mapSizeY = 2000;
                Array.Clear(Form1.mapFloor, 0, mapFloor.Length);
                
                mapEffect = true;
                HitBox f1 = new HitBox(200-moveMapX, 520+moveMapY, 1000, 70);
                HitBox f2 = new HitBox(1250-moveMapX, 600+moveMapY, 3000, 100);
                HitBox f3 = new HitBox(4300-moveMapX, 450+moveMapY, 500, 50);
                Array.Resize(ref Form1.mapFloor, 3);
                mapFloor.SetValue(f1, 0);
                mapFloor.SetValue(f2, 1);
                mapFloor.SetValue(f3, 2);
               
                Form1.player.playerMove();
                Form1.player.setPlayerImg();

                f1 = new HitBox(200 - moveMapX, 520 + moveMapY, 1000, 70); // 그래픽이 뒤틀리는것을 방지 하기 위해서 한번더 재정의 및 호출
                f2 = new HitBox(1250 - moveMapX, 600 + moveMapY, 3000, 100);
                f3 = new HitBox(4300 - moveMapX, 450 + moveMapY, 500, 50);
                mapFloor.SetValue(f1, 0);
                mapFloor.SetValue(f2, 1);
                mapFloor.SetValue(f3, 2);

                showMapFloor(graphics);

                theDoor.resetDoor(4500 - moveMapX, 100 + moveMapY);
                theDoor.doorFrame(graphics);

                if (theDoor.door.HitCheck(Player.playerBodyHitBox) && moveValue[(int)MoveValue.down])
                {
                    blackEffect = true;
                    changeStage = 3;
                }

                graphics.DrawImage(Form1.player.getPlayerImg(), Player.playerX, Player.playerY, Player.playerWidth, Player.playerheight);

                showControlPanel(graphics);
            }
            // 3:몬스터 첫만남
            if (stagIendex == 3)
            {
                mapSizeX = 7000;
                mapSizeY = 1000;
                Array.Clear(Form1.mapFloor, 0, mapFloor.Length);

                mapEffect = true;
                HitBox f1 = new HitBox(100- moveMapX, 500 + moveMapY, 900, 200);
                HitBox f2 = new HitBox(1100-moveMapX, 560 + moveMapY, 2000, 300);
                HitBox f3 = new HitBox(3200-moveMapX, 700 + moveMapY, 1000, 300);
                HitBox f4 = new HitBox(4400-moveMapX, 800 + moveMapY, 2000, 200);
                Array.Resize(ref Form1.mapFloor, 4);
                mapFloor.SetValue(f1, 0);
                mapFloor.SetValue(f2, 1);
                mapFloor.SetValue(f3, 2);
                mapFloor.SetValue(f4, 3);

                showMapFloor(graphics);

                Form1.player.playerMove();
                Form1.player.setPlayerImg();

                f1 = new HitBox(100 - moveMapX, 500 + moveMapY, 900, 200);
                f2 = new HitBox(1100 - moveMapX, 560 + moveMapY, 2000, 300);
                f3 = new HitBox(3200 - moveMapX, 700 + moveMapY, 1000, 300);
                f4 = new HitBox(4400 - moveMapX, 800 + moveMapY, 2000, 200);
                mapFloor.SetValue(f1, 0);
                mapFloor.SetValue(f2, 1);
                mapFloor.SetValue(f3, 2);
                mapFloor.SetValue(f4, 3);

                graphics.DrawImage(Form1.player.getPlayerImg(), Player.playerX, Player.playerY, Player.playerWidth, Player.playerheight);

                showControlPanel(graphics);
            }


            if ((Player.hp <= 0 || -1*moveMapY>mapSizeY) && stagIendex != 4444)
            {
                changeStage = 4444;
                blackEffect = true;
            }        

            if (stagIendex == 4444)
            {
                mapEffect = false;
                HitBox restart = new HitBox(1100, 60, 270, 60);
                
                graphics.FillRectangle(new SolidBrush(Color.Black), 0, 0, 1440, 900);
                
                switch (random.Next(0,9)) {
                    case 0:
                        {
                            graphics.DrawString("game over", new Font(fonts.Families[(int)FontName.BMEuljiro10yearslater], 70), new SolidBrush(Color.WhiteSmoke), 400, 415);
                            break;
                        }
                    case 1:
                        {
                            graphics.DrawString("Game over", new Font(fonts.Families[(int)FontName.BMEuljiro10yearslater], 70), new SolidBrush(Color.WhiteSmoke), 400, 415);
                            break;
                        }
                    case 2:
                        {
                            graphics.DrawString("gAme over", new Font(fonts.Families[(int)FontName.BMEuljiro10yearslater], 70), new SolidBrush(Color.WhiteSmoke), 400, 415);
                            break;
                        }
                    case 3:
                        {
                            graphics.DrawString("gaMe over", new Font(fonts.Families[(int)FontName.BMEuljiro10yearslater], 70), new SolidBrush(Color.WhiteSmoke), 400, 415);
                            break;
                        }
                    case 4:
                        {
                            graphics.DrawString("gamE over", new Font(fonts.Families[(int)FontName.BMEuljiro10yearslater], 70), new SolidBrush(Color.WhiteSmoke), 400, 415);
                            break;
                        }
                    case 5:
                        {
                            graphics.DrawString("game Over", new Font(fonts.Families[(int)FontName.BMEuljiro10yearslater], 70), new SolidBrush(Color.WhiteSmoke), 400, 415);
                            break;
                        }
                    case 6:
                        {
                            graphics.DrawString("game oVer", new Font(fonts.Families[(int)FontName.BMEuljiro10yearslater], 70), new SolidBrush(Color.WhiteSmoke), 400, 415);
                            break;
                        }
                    case 7:
                        {
                            graphics.DrawString("game ovEr", new Font(fonts.Families[(int)FontName.BMEuljiro10yearslater], 70), new SolidBrush(Color.WhiteSmoke), 400, 415);
                            break;
                        }
                    case 8:
                        {
                            graphics.DrawString("game oveR", new Font(fonts.Families[(int)FontName.BMEuljiro10yearslater], 70), new SolidBrush(Color.WhiteSmoke), 400, 415);
                            break;
                        }
                }
                if (restart.MouseHit())
                {
                    graphics.DrawString("RESTART", new Font(fonts.Families[(int)FontName.DOSMyungjo], 50), new SolidBrush(Color.White), 1100, 60);
                    if (mousePressed)
                    {
                        blackEffect = true;
                        changeStage = 0;
                        moveMapX = 0;
                        moveMapY = 0;
                        Form1.player = new Player();
                    }
                }
                else
                {
                    graphics.DrawString("RESTART", new Font(fonts.Families[(int)FontName.DOSMyungjo], 50), new SolidBrush(Color.Gray), 1100, 60);
                }
            }

            if (blackEffect)
            {
                blackAlpha += 10;
                int a = blackAlpha;
                
                if (blackAlpha >= 255)
                {
                    blackAlpha = -255;
                    stagIendex = changeStage;
                    changeStage = 0;
                    a = blackAlpha;
                    moveMapX = 0;
                    moveMapY = 0;
                }
                if ((blackAlpha - 10) < 0 && blackAlpha >= 0)
                {
                    blackEffect = false;

                    blackAlpha = 0;
                }
                if (a < 0)
                {
                    a = (a * -1);
                }
                graphics.FillRectangle(new SolidBrush(Color.FromArgb(a,Color.Black)), new Rectangle(0, 0, 1440, 900));
            }

        }

        public void GetMouseMove(object sender, MouseEventArgs e)
        {
            mouseX = e.X;
            mouseY = e.Y;
        }

        public void GetMousePressTrue(object sender, MouseEventArgs e)
        {
            mousePressed = true;
            
        }

        public void GetMousePressFalse(object sender, MouseEventArgs e)
        {
            mousePressed = false;
        }

         
        
        public static double DeltaTime() // 델타타임은 (현재틱수 - 이전 틱수) 이다.(성능이 높을수록 델타타임이 낮다(틱수차이가 크지 않기 때문))
        {
            Stopwatch sw = new Stopwatch();
            double before = 0;
            double total = 0;
            for (int a = 0; a<30 ;a++) // 가끔 값이 뛰는 경우가 있어, 평균을 도출하는 방식으로 뛰는 값을 줄인다.
            {
                sw.Start();
                double now = sw.ElapsedTicks;
                double delta = now - before;
                before = now;
                sw.Stop();
                total += delta;
            }

            return total/30;
        }

        public void GetKeyboardTrue(object sender, KeyEventArgs KeyEvent)
        {
            if (KeyEvent.KeyCode == Keys.Space)
            {
                SetMoveValue(MoveValue.jump, true);
            }

            if (KeyEvent.KeyCode == Keys.D || KeyEvent.KeyCode == Keys.Right)
            {
                SetMoveValue(MoveValue.right, true);
            }


            if (KeyEvent.KeyCode == Keys.S || KeyEvent.KeyCode == Keys.Down)
            {
                SetMoveValue(MoveValue.down, true);
            }


            if (KeyEvent.KeyCode == Keys.A || KeyEvent.KeyCode == Keys.Left)
            {
                SetMoveValue(MoveValue.left, true);
            }  


            if (KeyEvent.KeyCode == Keys.W || KeyEvent.KeyCode == Keys.Up)
            {
                SetMoveValue(MoveValue.up, true);
            }
        }
        public void GetKeyboardFalse(object sender, KeyEventArgs KeyEvent)
        {
            if (KeyEvent.KeyCode == Keys.D || KeyEvent.KeyCode == Keys.Right)
            {
                SetMoveValue(MoveValue.right, false);
            }


            if (KeyEvent.KeyCode == Keys.S || KeyEvent.KeyCode == Keys.Down)
            {
                SetMoveValue(MoveValue.down, false);
            }


            if (KeyEvent.KeyCode == Keys.A || KeyEvent.KeyCode == Keys.Left)
            {
                SetMoveValue(MoveValue.left, false);
            }


            if (KeyEvent.KeyCode == Keys.W || KeyEvent.KeyCode == Keys.Up)
            {
                SetMoveValue(MoveValue.up, false);
            }
        }
    }
}