using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model.Game.Geometry;

namespace Model.Game.PhysicalObjects
{
    public class Spike : PhysicalObject
    {
        private double _hight;
        private Direction _direction;

        public Spike(Point parPosition, Point parMinCoord, Point parMaxCoord, double parHight, Direction parDirection) : base(parPosition, parMinCoord, parMaxCoord)
        {
            _hight = parHight;
            _direction = parDirection;
            DefinePoints();
        }

        public override void DefinePoints()
        {
            base.DefinePoints();

            double hight = _hight;
            double cotangent = hight / Math.Sqrt(3);
            double hypotenuse = 2 * cotangent;

            switch (_direction)
            {
                case Direction.Up:
                    {
                        AddCorner(Position + new Point(cotangent, hight));
                        AddCorner(Position + new Point(hypotenuse, 0));
                        break;
                    }
                case Direction.Down:
                    {
                        AddCorner(Position + new Point(cotangent, -hight));
                        AddCorner(Position + new Point(hypotenuse, 0));
                        break;
                    }
                case Direction.Right:
                    {
                        AddCorner(Position + new Point(0, hypotenuse));
                        AddCorner(Position + new Point(hight, cotangent));
                        break;
                    }
                case Direction.Left:
                    {
                        AddCorner(Position + new Point(0, hypotenuse));
                        AddCorner(Position + new Point(-hight, cotangent));
                        break;
                    }
            }
        }

    }
}
