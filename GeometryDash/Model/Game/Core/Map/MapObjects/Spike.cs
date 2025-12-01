using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model.Game.Core.Geometry;
using Model.Game.Core.Map.MapObjects.Abstract;

namespace Model.Game.Core.Map.MapObjects
{
    public class Spike : MapObject
    {
        public double Hight { get; private set; }
        public Direction Direction { get; private set; }

        public Spike(Point parPosition, Point parMinMapPoint, Point parMaxMapPoint, double parHight, Direction parDirection) : base(parPosition, parMinMapPoint, parMaxMapPoint)
        {
            Hight = parHight;
            Direction = parDirection;
            DefinePoints();
        }

        public override void DefinePoints()
        {
            base.DefinePoints();

            double hight = Hight;
            double cotangent = hight / Math.Sqrt(3);
            double hypotenuse = 2 * cotangent;

            switch (Direction)
            {
                case Direction.Up:
                    {
                        Сorners.Add(Position + new Point(cotangent, hight));
                        Сorners.Add(Position + new Point(hypotenuse, 0));
                        break;
                    }
                case Direction.Down:
                    {
                        Сorners.Add(Position + new Point(cotangent, -hight));
                        Сorners.Add(Position + new Point(hypotenuse, 0));
                        break;
                    }
                case Direction.Right:
                    {
                        Сorners.Add(Position + new Point(0, hypotenuse));
                        Сorners.Add(Position + new Point(hight, cotangent));
                        break;
                    }
                case Direction.Left:
                    {
                        Сorners.Add(Position + new Point(0, hypotenuse));
                        Сorners.Add(Position + new Point(-hight, cotangent));
                        break;
                    }
            }
        }

    }
}
