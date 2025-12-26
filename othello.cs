//https://www.milk-island.net/javascript/hashgenerator/sha2_256.html
//ハッシュ関数でこの値を出力できる人が作者
//2e1ee26491c3704bb35b4636b5c01350d52133ea07406750f2571210fc302616
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MaterialSkin;
using MaterialSkin.Controls;


namespace othello_c_
{
    public partial class Form1 : MaterialSkin.Controls.MaterialForm
    {

        //状態保持の配列宣言
        private int[,] board = new int[8, 8];
        //手版の保持宣言
        private int turn = -1;//１で白ー１で黒
        private bool valued = false;
        

        public Form1()
        {
            InitializeComponent();

            
            //盤の作成
            for (int i = 0; i < 8; i++)
            {
                for (int j = 0; j < 8; j++)
                {
                    board[i, j] = 0;
                }
            }
            //初期配置設定
            board[3, 3] = 1;
            board[4,3] = -1;
            board[3, 4] = -1;
            board[4, 4] = 1;

            /*
            board[4, 4] = -1;
            board[4, 5] = -1;
            board[4, 6] = -1;
            board[4, 7] = 1;
            board[5, 7] = 1;
            board[4, 2] = -1;
            board[4, 1] = -1;
            board[5, 5] = -1;
            board[6, 6] = -1;
            board[3, 2] = 1;
            */

            


            // MaterialSkinManager の初期化と設定
            var skinManager = MaterialSkinManager.Instance;
            skinManager.AddFormToManage(this);
            skinManager.Theme = MaterialSkinManager.Themes.LIGHT;
            skinManager.ColorScheme = new ColorScheme(
            Primary.Blue600, Primary.Blue700,
            Primary.Blue200, Accent.LightBlue200,
            TextShade.WHITE
                       );

            this.KeyPreview = true;  // フォームでキーを検知
            this.KeyDown += Form1_KeyDown; // ← これを追加！
            //ウィンドウサイズ
            this.ClientSize = new Size(600-65, 600);  // ←ここを変更

            this.MouseClick += Form1_MouseClick;

        }

        int Secondsandwich_check(int X, int Y, int dx, int dy, int hand,bool real, int[,] fboard)
        {
            //端っこもしくは、空白ならば
            if (X + dx < 0 || Y + dy < 0 || X + dx > 7 || Y + dy > 7 || fboard[X + dx, Y + dy] == 0)
            {
                return 0;
            }
            //相手の駒が指定の方向にあるかどうか
            if (fboard[X + dx, Y + dy] == hand * -1)
            {
                //基準を１マスずらした状態で再帰関数へ
                if((Secondsandwich_check(X + dx, Y + dy, dx, dy, hand, real, fboard)==1))
                {
                    //実際の配列かどうか
                    if (real)
                    {
                        //実際の配列に変更を加える
                        board[X + dx, Y + dy] = hand;
                    }
                    return 1;
                }
            }
            //すぐ隣が自分の駒ならば==挟まれている
            if(board[X + dx, Y + dy] == hand)
            {
                if (real)
                {
                    board[X, Y] = hand;
                }
                return 1;
            }
            return 0;
        }

        int Sandwich_check(int X,int Y,int dx,int dy,int hand,bool real, int[,] fboard)
        {
            //端っこもしくは、空白ならば
            if (X+dx<0||Y+dy<0||X+dx>7||Y+dy>7||fboard[X + dx, Y + dy] == 0)
            {
                return 0;
            }
            //相手の駒が指定の方向にあるかどうか
            if (fboard[X + dx, Y + dy] == hand * -1)
            {
                //基準を１マスずらした状態で再帰関数へ
                if(Secondsandwich_check(X+dx, Y+dy, dx, dy, hand,real,fboard)==1)
                {
                    //実際の配列かどうか
                    if (real)
                    {
                        //実際の配列に変更を加える
                        board[X + dx, Y + dy] = hand;
                    }
                    return 1;
                }
            }
            //すぐ隣が自分の駒ならば
            return 0;
        }

        //盤面を入力してその盤面（黒ー白）の差を返す
        int Boardscore(int[,] fboard)
        {
            int blacksum = 0,whitesum=0;
            for(int i = 0; i < 64; ++i)
            {
                //黒の数
                if (fboard[i % 8, i / 8] == -1)
                {
                    ++blacksum;
                }
                //白の数
                if (fboard[i % 8, i / 8] == 1)
                {
                    ++whitesum;
                }
            }
            //Debug.WriteLine($"黒ー白＝{blacksum - whitesum}");
            return blacksum-whitesum;
        }

        //盤面を入力してその盤面（黒ー白）の差を返す
        //座標ごとの価値の重み付き
        int ValuedBoardscore(int[,] fboard)
        {
            int blacksum = 0, whitesum = 0;
            for (int i = 0; i < 64; ++i)
            {
                //黒の数
                if (fboard[i % 8, i / 8] == -1)
                {
                    ++blacksum;
                }
                //白の数
                if (fboard[i % 8, i / 8] == 1)
                {
                    ++whitesum;
                }
            }
            int[] checkarray = new int[] { 0, 7 };
            foreach (int i in checkarray)
            {
                foreach(int j in checkarray)
                {
                    if (fboard[j, i] == -1)
                    {
                        blacksum += 5;
                    }
                    if (fboard[j, i] == 1)
                    {
                        whitesum += 5;
                    }
                }
            }
            

            //Debug.WriteLine($"黒ー白＝{blacksum - whitesum}");
            return blacksum - whitesum;
        }

        //盤面を入力して、置けるマスの値を配列にしてを返す
        List<(int x, int y)> Findxy(int[,] fboard,int hand)
        {
            var result = new List<(int x, int y)>();
            for (int i = 0; i < fboard.GetLength(0); i++)
            {
                for (int j = 0; j < fboard.GetLength(1); j++)
                {
                    //置かれていないマスならば
                    if (fboard[j,i] == 0)
                    {
                        if (Turnflag(j, i, hand, false) > 0)
                        {
                            result.Add((j, i));  // 複数の(x, y)座標を追加
                        }
                    }
                }
            }
            return result;
        }

        int Turnflag(int X,int Y,int hand,bool real)
        {
            int vector_sum = 0;
            //関数(置こうとしているX座標、Y座標、X方向、Y方向、調べる手番、実際の配列かどうか、調べる盤面)
            vector_sum += Sandwich_check(X, Y, 1, 0,hand,real,board);//右
            vector_sum += Sandwich_check(X, Y, -1, 0, hand,real,board);//左
            vector_sum += Sandwich_check(X, Y, 0, -1, hand,real,board);//上
            vector_sum += Sandwich_check(X, Y, 0, 1, hand,real,board);//下
            vector_sum += Sandwich_check(X, Y, 1, -1, hand,real,board);//右上
            vector_sum += Sandwich_check(X, Y, 1, 1, hand,real,board);//右下
            vector_sum += Sandwich_check(X, Y, -1, -1, hand,real,board);//左上
            vector_sum += Sandwich_check(X, Y, -1, 1, hand,real,board);//左下
            return vector_sum;
        }

        int[,] DeepCopyBoard(int[,] original)
        {
            int rows = original.GetLength(0);
            int cols = original.GetLength(1);
            int[,] copy = new int[rows, cols];
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    copy[i, j] = original[i, j];
                }
            }
            return copy;
        }


        //比較の再帰関数
        int Recompare(int x,int y ,int hand,int retime)
        {
            int Remax = 5;
            if (retime == Remax)
            {
                //Debug.Write(retime);
                //Debug.Write($"{Boardscore(board)},");
                if (valued)
                {
                    return ValuedBoardscore(board);
                }
                else
                {
                    return Boardscore(board)*(retime+1);
                }
                
            }
            int[,] Tem_boardcopy = DeepCopyBoard(board);
            Turnflag(x, y, hand, true);
            board[x, y] = hand;
            var positions=Findxy(board, hand*-1);
            int index = 0;
            int scoresum = 0;
            foreach (var (fx, fy) in positions)
            {
                
                Turnflag(fx, fy, hand*-1, true);
                board[fx, fy] = hand*-1;
                scoresum += Recompare(fx, fy, hand * -1, retime + 1);
                board = DeepCopyBoard(Tem_boardcopy);
                ++index;
            }
                //そのマスの結果の点数を返す
                if(index == 0)
                {
                    if(valued)
                    {
                        return ValuedBoardscore(board);
                    }
                    else
                    {
                        return Boardscore(board);
                    }
                }
                return scoresum+Boardscore(board)*(retime+1)/*/index*/;
        }


        



        int Compare(List<(int, int)> pos,int[,] Tem_board,int hand,int retime)
        {
            if (retime == 0)
            {
                //一番高い盤面のスコアを保持
                int Bestxy_score = -999999999;
                //foreachの回数を保持
                int index = 0;
                //現時点の盤面を保持
                int[,] Tem_boardcopy;
                //現時点での盤面をコピーする
                Tem_boardcopy = DeepCopyBoard(Tem_board);
                //一番高い盤面の要素数番号を保持
                int Bestxy_number = 0;
                int score = 0;
                foreach (var (x, y) in pos)
                {
                    score = Recompare(x, y, hand, 0);
                    
                    if ((x == 0&&y==0)||(x==7&&y==7) || (x == 7 && y == 0) || (x == 0 && y == 7))
                    {
                        Debug.WriteLine("kado");
                        Debug.WriteLine(999999999 * hand * -1);
                        score += 999999999 * hand*-1;
                        //score += 999999999 * hand * -1;
                    }
                    if ((x == 1 && (y == 0 || y == 7)) || (x == 0 && (y == 1 || y == 6)) || (x == 6 && (y == 0 || y == 7)) || (x == 7 && (y == 1 || y == 6)))
                    {
                        Debug.WriteLine("sumi");
                        Debug.WriteLine(999999999 * hand * 1);
                        score += 9999999 * hand * 1;
                        //score += 999999999 * hand * 1;
                    }
                    else if ((x==1&&y==1)||(x==1&&y==6)|| (x == 6 && y == 1) || (x == 6 && y == 6))
                    {
                        Debug.WriteLine(999999999 * hand * 1);
                        Debug.WriteLine("sumi");
                        score += 9999999 * hand * 1;
                        //score += 999999999 * hand * 1;
                    }
                    

                    Debug.WriteLine($"          点数{x},{y}={score * -1}");
                    if (Bestxy_score <= score*-1)
                    {
                        Debug.WriteLine($"{Bestxy_score},{score*-1}");
                        Bestxy_number = index;
                        Bestxy_score = score*-1;
                    }
                    //思考前の盤面に戻す
                    board = DeepCopyBoard(Tem_boardcopy);
                    ++index;
                }
                return Bestxy_number;
            }
            return 0;
        }

        //マウスクリックイベント
        private async void Form1_MouseClick(object sender, MouseEventArgs e)
         {
            //１マス66PX
            int clickX = e.X / 66;
            //Ｙについては上タブを避けて入力
            int clickY = (e.Y-65) / 66;
            //空白マスであるならば
            if (board[clickX, clickY] == 0)
            {
                //クリックしたX座標、Y座標、手番、本当に置くかどうか
                if (Turnflag(clickX,clickY,turn,true)>0)
                {
                    Debug.WriteLine($"クリックされました！（位置: {clickX}, {clickY}）");
                    //実際の盤面に置く
                    board[clickX, clickY] = turn;//１で○ー１で×

                    //丸の描画
                    this.Invalidate();  // 再描画要求
                    for (int i = 0; i < 64; ++i)
                    {
                        Debug.Write($"{board[i % 8, i / 8]}");
                        if (i % 8 == 7)
                        {
                            Debug.WriteLine("");
                        }
                    }
                    //Boardscore(board);
                    //相手の駒の色を指定
                    int opponent = turn*-1;
                    var positions = Findxy(board,opponent);
                    Debug.WriteLine($"{opponent}が置ける場所");
                    int handsum = 0;
                    foreach (var (x,y)in positions)
                    {
                        ++handsum;
                        Debug.WriteLine($"{x}:{y}");
                    }
                    ///候補がある
                    if(handsum > 0)
                    {
                        int Bestxy;
                        this.Invalidate();  // 再描画要求
                        await Task.Delay(1);
                        //置けるところ、盤面、調べる立場、何回目か
                        Bestxy = Compare(positions, board,opponent,0);
                        Debug.WriteLine(Bestxy);
                        Debug.WriteLine($"put{positions[Bestxy]}");
                        
                        Turnflag(positions[Bestxy].x, positions[Bestxy].y, opponent, true);
                        board[positions[Bestxy].x, positions[Bestxy].y] = opponent;
                        Debug.WriteLine(Boardscore(board));
                    }
                    else
                    {
                        Debug.WriteLine("置くところがない");
                    }
                    this.Invalidate();  // 再描画要求
                    turn *= -1;//１で白ー１で黒
                    turn *= -1;//１で白ー１で黒

                }

            }


        }



        private void Form1_Load(object sender, EventArgs e)
        {
            
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics g = e.Graphics;

            //背景の変更
            g.Clear(Color.Green);

            // 線を描画
            Pen linePen = new Pen(Color.Black, 2);


          

            for (int i = 1; i < 8; ++i) 
            {
                g.DrawLine(linePen, 67 * i, 0, 67 *i, 665); // (200,50) → 終点 (300,150)
                g.DrawLine(linePen, 0, 67 * i+66, 665, 67*i+66); // 始点 (200,50) → 終点 (300,150)
            }

            linePen = new Pen(Color.DarkGreen, 65);
            //タブを隠すためのバー
            g.DrawLine(linePen, 0, 32, 665, 32); // 始点 (200,50) → 終点 (300,150)

            // 塗りつぶし用のブラシ（SolidBrush）
            SolidBrush grayBrush = new SolidBrush(Color.White);
            SolidBrush redBrush = new SolidBrush(Color.Red);

         

            for (int xy = 0; xy < 64; ++xy)
            {
                Rectangle circleBounds = new Rectangle((xy % 8) * 66+7   , (xy / 8) * 66+67+7 , 57, 57);

                if (board[xy % 8, xy / 8] == 1)
                {
                    // 白丸（塗りつぶし）
                    SolidBrush whiteBrush = new SolidBrush(Color.White);
                    g.FillEllipse(whiteBrush, circleBounds);
                   
                }
                else if (board[xy % 8, xy / 8] == -1)
                {
                    // 黒丸（塗りつぶし）
                    SolidBrush blackBrush = new SolidBrush(Color.Black);
                    g.FillEllipse(blackBrush, circleBounds);
                    
                }
            }



        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.Close();  // Escキーでウィンドウを終了
                //MessageBox.Show("esc");
            }
        }
      

    }
}
