/*
 *  https://pastebin.com/X8WkNri7
 *  with removed Vector4 swizzles and syntax changes to make it more concise
 *
 *  Vector Swizzle Extensions by Tyler Glaiel
 *  Version 1.0b- includes swizzles for "0" and "1"
 *  Sample Usage:
        Vector2 a = new Vector2(1, 2);
        Debug.Log(b); //outputs (2.0, 1.0, 1.0, 2.0)

    0 and 1 swizzling sample usage:
        Vector3 position = new Vector3(20, 10, 5);
        Vector3 flattened_position = position.x0z();
        Debug.log(flattened_position); //outputs (20.0, 0.0, 5.0);
    note: swizzles that start with a 0 or 1 have an underscore in front of them
*/

using UnityEngine;

namespace leoschweiger.Core.Extensions
{
    public static class Vector2Swizzles
    {
        //swizzles of size 2
        public static Vector2 _11(this Vector2 a) => new(1.0f, 1.0f);

        public static Vector2 _01(this Vector2 a) => new(0.0f, 1.0f);

        public static Vector2 x1(this Vector2 a) => new(a.x, 1.0f);

        public static Vector2 y1(this Vector2 a) => new(a.y, 1.0f);

        public static Vector2 _10(this Vector2 a) => new(1.0f, 0.0f);

        public static Vector2 _00(this Vector2 a) => new(0.0f, 0.0f);

        public static Vector2 x0(this Vector2 a) => new(a.x, 0.0f);

        public static Vector2 y0(this Vector2 a) => new(a.y, 0.0f);

        public static Vector2 _1x(this Vector2 a) => new(1.0f, a.x);

        public static Vector2 _0x(this Vector2 a) => new(0.0f, a.x);

        public static Vector2 xx(this Vector2 a) => new(a.x, a.x);

        public static Vector2 yx(this Vector2 a) => new(a.y, a.x);

        public static Vector2 _1y(this Vector2 a) => new(1.0f, a.y);

        public static Vector2 _0y(this Vector2 a) => new(0.0f, a.y);

        public static Vector2 xy(this Vector2 a) => new(a.x, a.y);

        public static Vector2 yy(this Vector2 a) => new(a.y, a.y);

        //swizzles of size 3
        public static Vector3 _111(this Vector2 a) => new(1.0f, 1.0f, 1.0f);

        public static Vector3 _011(this Vector2 a) => new(0.0f, 1.0f, 1.0f);

        public static Vector3 x11(this Vector2 a) => new(a.x, 1.0f, 1.0f);

        public static Vector3 y11(this Vector2 a) => new(a.y, 1.0f, 1.0f);

        public static Vector3 _101(this Vector2 a) => new(1.0f, 0.0f, 1.0f);

        public static Vector3 _001(this Vector2 a) => new(0.0f, 0.0f, 1.0f);

        public static Vector3 x01(this Vector2 a) => new(a.x, 0.0f, 1.0f);

        public static Vector3 y01(this Vector2 a) => new(a.y, 0.0f, 1.0f);

        public static Vector3 _1x1(this Vector2 a) => new(1.0f, a.x, 1.0f);

        public static Vector3 _0x1(this Vector2 a) => new(0.0f, a.x, 1.0f);

        public static Vector3 xx1(this Vector2 a) => new(a.x, a.x, 1.0f);

        public static Vector3 yx1(this Vector2 a) => new(a.y, a.x, 1.0f);

        public static Vector3 _1y1(this Vector2 a) => new(1.0f, a.y, 1.0f);

        public static Vector3 _0y1(this Vector2 a) => new(0.0f, a.y, 1.0f);

        public static Vector3 xy1(this Vector2 a) => new(a.x, a.y, 1.0f);

        public static Vector3 yy1(this Vector2 a) => new(a.y, a.y, 1.0f);

        public static Vector3 _110(this Vector2 a) => new(1.0f, 1.0f, 0.0f);

        public static Vector3 _010(this Vector2 a) => new(0.0f, 1.0f, 0.0f);

        public static Vector3 x10(this Vector2 a) => new(a.x, 1.0f, 0.0f);

        public static Vector3 y10(this Vector2 a) => new(a.y, 1.0f, 0.0f);

        public static Vector3 _100(this Vector2 a) => new(1.0f, 0.0f, 0.0f);

        public static Vector3 _000(this Vector2 a) => new(0.0f, 0.0f, 0.0f);

        public static Vector3 x00(this Vector2 a) => new(a.x, 0.0f, 0.0f);

        public static Vector3 y00(this Vector2 a) => new(a.y, 0.0f, 0.0f);

        public static Vector3 _1x0(this Vector2 a) => new(1.0f, a.x, 0.0f);

        public static Vector3 _0x0(this Vector2 a) => new(0.0f, a.x, 0.0f);

        public static Vector3 xx0(this Vector2 a) => new(a.x, a.x, 0.0f);

        public static Vector3 yx0(this Vector2 a) => new(a.y, a.x, 0.0f);

        public static Vector3 _1y0(this Vector2 a) => new(1.0f, a.y, 0.0f);

        public static Vector3 _0y0(this Vector2 a) => new(0.0f, a.y, 0.0f);

        public static Vector3 xy0(this Vector2 a) => new(a.x, a.y, 0.0f);

        public static Vector3 yy0(this Vector2 a) => new(a.y, a.y, 0.0f);

        public static Vector3 _11x(this Vector2 a) => new(1.0f, 1.0f, a.x);

        public static Vector3 _01x(this Vector2 a) => new(0.0f, 1.0f, a.x);

        public static Vector3 x1x(this Vector2 a) => new(a.x, 1.0f, a.x);

        public static Vector3 y1x(this Vector2 a) => new(a.y, 1.0f, a.x);

        public static Vector3 _10x(this Vector2 a) => new(1.0f, 0.0f, a.x);

        public static Vector3 _00x(this Vector2 a) => new(0.0f, 0.0f, a.x);

        public static Vector3 x0x(this Vector2 a) => new(a.x, 0.0f, a.x);

        public static Vector3 y0x(this Vector2 a) => new(a.y, 0.0f, a.x);

        public static Vector3 _1xx(this Vector2 a) => new(1.0f, a.x, a.x);

        public static Vector3 _0xx(this Vector2 a) => new(0.0f, a.x, a.x);

        public static Vector3 xxx(this Vector2 a) => new(a.x, a.x, a.x);

        public static Vector3 yxx(this Vector2 a) => new(a.y, a.x, a.x);

        public static Vector3 _1yx(this Vector2 a) => new(1.0f, a.y, a.x);

        public static Vector3 _0yx(this Vector2 a) => new(0.0f, a.y, a.x);

        public static Vector3 xyx(this Vector2 a) => new(a.x, a.y, a.x);

        public static Vector3 yyx(this Vector2 a) => new(a.y, a.y, a.x);

        public static Vector3 _11y(this Vector2 a) => new(1.0f, 1.0f, a.y);

        public static Vector3 _01y(this Vector2 a) => new(0.0f, 1.0f, a.y);

        public static Vector3 x1y(this Vector2 a) => new(a.x, 1.0f, a.y);

        public static Vector3 y1y(this Vector2 a) => new(a.y, 1.0f, a.y);

        public static Vector3 _10y(this Vector2 a) => new(1.0f, 0.0f, a.y);

        public static Vector3 _00y(this Vector2 a) => new(0.0f, 0.0f, a.y);

        public static Vector3 x0y(this Vector2 a) => new(a.x, 0.0f, a.y);

        public static Vector3 y0y(this Vector2 a) => new(a.y, 0.0f, a.y);

        public static Vector3 _1xy(this Vector2 a) => new(1.0f, a.x, a.y);

        public static Vector3 _0xy(this Vector2 a) => new(0.0f, a.x, a.y);

        public static Vector3 xxy(this Vector2 a) => new(a.x, a.x, a.y);

        public static Vector3 yxy(this Vector2 a) => new(a.y, a.x, a.y);

        public static Vector3 _1yy(this Vector2 a) => new(1.0f, a.y, a.y);

        public static Vector3 _0yy(this Vector2 a) => new(0.0f, a.y, a.y);

        public static Vector3 xyy(this Vector2 a) => new(a.x, a.y, a.y);

        public static Vector3 yyy(this Vector2 a) => new(a.y, a.y, a.y);
    }

    public static class Vector3Swizzles
    {
        //swizzles of size 2
        public static Vector2 _11(this Vector3 a) => new(1.0f, 1.0f);

        public static Vector2 _01(this Vector3 a) => new(0.0f, 1.0f);

        public static Vector2 x1(this Vector3 a) => new(a.x, 1.0f);

        public static Vector2 y1(this Vector3 a) => new(a.y, 1.0f);

        public static Vector2 z1(this Vector3 a) => new(a.z, 1.0f);

        public static Vector2 _10(this Vector3 a) => new(1.0f, 0.0f);

        public static Vector2 _00(this Vector3 a) => new(0.0f, 0.0f);

        public static Vector2 x0(this Vector3 a) => new(a.x, 0.0f);

        public static Vector2 y0(this Vector3 a) => new(a.y, 0.0f);

        public static Vector2 z0(this Vector3 a) => new(a.z, 0.0f);

        public static Vector2 _1x(this Vector3 a) => new(1.0f, a.x);

        public static Vector2 _0x(this Vector3 a) => new(0.0f, a.x);

        public static Vector2 xx(this Vector3 a) => new(a.x, a.x);

        public static Vector2 yx(this Vector3 a) => new(a.y, a.x);

        public static Vector2 zx(this Vector3 a) => new(a.z, a.x);

        public static Vector2 _1y(this Vector3 a) => new(1.0f, a.y);

        public static Vector2 _0y(this Vector3 a) => new(0.0f, a.y);

        public static Vector2 xy(this Vector3 a) => new(a.x, a.y);

        public static Vector2 yy(this Vector3 a) => new(a.y, a.y);

        public static Vector2 zy(this Vector3 a) => new(a.z, a.y);

        public static Vector2 _1z(this Vector3 a) => new(1.0f, a.z);

        public static Vector2 _0z(this Vector3 a) => new(0.0f, a.z);

        public static Vector2 xz(this Vector3 a) => new(a.x, a.z);

        public static Vector2 yz(this Vector3 a) => new(a.y, a.z);

        public static Vector2 zz(this Vector3 a) => new(a.z, a.z);

        //swizzles of size 3
        public static Vector3 _111(this Vector3 a) => new(1.0f, 1.0f, 1.0f);

        public static Vector3 _011(this Vector3 a) => new(0.0f, 1.0f, 1.0f);

        public static Vector3 x11(this Vector3 a) => new(a.x, 1.0f, 1.0f);

        public static Vector3 y11(this Vector3 a) => new(a.y, 1.0f, 1.0f);

        public static Vector3 z11(this Vector3 a) => new(a.z, 1.0f, 1.0f);

        public static Vector3 _101(this Vector3 a) => new(1.0f, 0.0f, 1.0f);

        public static Vector3 _001(this Vector3 a) => new(0.0f, 0.0f, 1.0f);

        public static Vector3 x01(this Vector3 a) => new(a.x, 0.0f, 1.0f);

        public static Vector3 y01(this Vector3 a) => new(a.y, 0.0f, 1.0f);

        public static Vector3 z01(this Vector3 a) => new(a.z, 0.0f, 1.0f);

        public static Vector3 _1x1(this Vector3 a) => new(1.0f, a.x, 1.0f);

        public static Vector3 _0x1(this Vector3 a) => new(0.0f, a.x, 1.0f);

        public static Vector3 xx1(this Vector3 a) => new(a.x, a.x, 1.0f);

        public static Vector3 yx1(this Vector3 a) => new(a.y, a.x, 1.0f);

        public static Vector3 zx1(this Vector3 a) => new(a.z, a.x, 1.0f);

        public static Vector3 _1y1(this Vector3 a) => new(1.0f, a.y, 1.0f);

        public static Vector3 _0y1(this Vector3 a) => new(0.0f, a.y, 1.0f);

        public static Vector3 xy1(this Vector3 a) => new(a.x, a.y, 1.0f);

        public static Vector3 yy1(this Vector3 a) => new(a.y, a.y, 1.0f);

        public static Vector3 zy1(this Vector3 a) => new(a.z, a.y, 1.0f);

        public static Vector3 _1z1(this Vector3 a) => new(1.0f, a.z, 1.0f);

        public static Vector3 _0z1(this Vector3 a) => new(0.0f, a.z, 1.0f);

        public static Vector3 xz1(this Vector3 a) => new(a.x, a.z, 1.0f);

        public static Vector3 yz1(this Vector3 a) => new(a.y, a.z, 1.0f);

        public static Vector3 zz1(this Vector3 a) => new(a.z, a.z, 1.0f);

        public static Vector3 _110(this Vector3 a) => new(1.0f, 1.0f, 0.0f);

        public static Vector3 _010(this Vector3 a) => new(0.0f, 1.0f, 0.0f);

        public static Vector3 x10(this Vector3 a) => new(a.x, 1.0f, 0.0f);

        public static Vector3 y10(this Vector3 a) => new(a.y, 1.0f, 0.0f);

        public static Vector3 z10(this Vector3 a) => new(a.z, 1.0f, 0.0f);

        public static Vector3 _100(this Vector3 a) => new(1.0f, 0.0f, 0.0f);

        public static Vector3 _000(this Vector3 a) => new(0.0f, 0.0f, 0.0f);

        public static Vector3 x00(this Vector3 a) => new(a.x, 0.0f, 0.0f);

        public static Vector3 y00(this Vector3 a) => new(a.y, 0.0f, 0.0f);

        public static Vector3 z00(this Vector3 a) => new(a.z, 0.0f, 0.0f);

        public static Vector3 _1x0(this Vector3 a) => new(1.0f, a.x, 0.0f);

        public static Vector3 _0x0(this Vector3 a) => new(0.0f, a.x, 0.0f);

        public static Vector3 xx0(this Vector3 a) => new(a.x, a.x, 0.0f);

        public static Vector3 yx0(this Vector3 a) => new(a.y, a.x, 0.0f);

        public static Vector3 zx0(this Vector3 a) => new(a.z, a.x, 0.0f);

        public static Vector3 _1y0(this Vector3 a) => new(1.0f, a.y, 0.0f);

        public static Vector3 _0y0(this Vector3 a) => new(0.0f, a.y, 0.0f);

        public static Vector3 xy0(this Vector3 a) => new(a.x, a.y, 0.0f);

        public static Vector3 yy0(this Vector3 a) => new(a.y, a.y, 0.0f);

        public static Vector3 zy0(this Vector3 a) => new(a.z, a.y, 0.0f);

        public static Vector3 _1z0(this Vector3 a) => new(1.0f, a.z, 0.0f);

        public static Vector3 _0z0(this Vector3 a) => new(0.0f, a.z, 0.0f);

        public static Vector3 xz0(this Vector3 a) => new(a.x, a.z, 0.0f);

        public static Vector3 yz0(this Vector3 a) => new(a.y, a.z, 0.0f);

        public static Vector3 zz0(this Vector3 a) => new(a.z, a.z, 0.0f);

        public static Vector3 _11x(this Vector3 a) => new(1.0f, 1.0f, a.x);

        public static Vector3 _01x(this Vector3 a) => new(0.0f, 1.0f, a.x);

        public static Vector3 x1x(this Vector3 a) => new(a.x, 1.0f, a.x);

        public static Vector3 y1x(this Vector3 a) => new(a.y, 1.0f, a.x);

        public static Vector3 z1x(this Vector3 a) => new(a.z, 1.0f, a.x);

        public static Vector3 _10x(this Vector3 a) => new(1.0f, 0.0f, a.x);

        public static Vector3 _00x(this Vector3 a) => new(0.0f, 0.0f, a.x);

        public static Vector3 x0x(this Vector3 a) => new(a.x, 0.0f, a.x);

        public static Vector3 y0x(this Vector3 a) => new(a.y, 0.0f, a.x);

        public static Vector3 z0x(this Vector3 a) => new(a.z, 0.0f, a.x);

        public static Vector3 _1xx(this Vector3 a) => new(1.0f, a.x, a.x);

        public static Vector3 _0xx(this Vector3 a) => new(0.0f, a.x, a.x);

        public static Vector3 xxx(this Vector3 a) => new(a.x, a.x, a.x);

        public static Vector3 yxx(this Vector3 a) => new(a.y, a.x, a.x);

        public static Vector3 zxx(this Vector3 a) => new(a.z, a.x, a.x);

        public static Vector3 _1yx(this Vector3 a) => new(1.0f, a.y, a.x);

        public static Vector3 _0yx(this Vector3 a) => new(0.0f, a.y, a.x);

        public static Vector3 xyx(this Vector3 a) => new(a.x, a.y, a.x);

        public static Vector3 yyx(this Vector3 a) => new(a.y, a.y, a.x);

        public static Vector3 zyx(this Vector3 a) => new(a.z, a.y, a.x);

        public static Vector3 _1zx(this Vector3 a) => new(1.0f, a.z, a.x);

        public static Vector3 _0zx(this Vector3 a) => new(0.0f, a.z, a.x);

        public static Vector3 xzx(this Vector3 a) => new(a.x, a.z, a.x);

        public static Vector3 yzx(this Vector3 a) => new(a.y, a.z, a.x);

        public static Vector3 zzx(this Vector3 a) => new(a.z, a.z, a.x);

        public static Vector3 _11y(this Vector3 a) => new(1.0f, 1.0f, a.y);

        public static Vector3 _01y(this Vector3 a) => new(0.0f, 1.0f, a.y);

        public static Vector3 x1y(this Vector3 a) => new(a.x, 1.0f, a.y);

        public static Vector3 y1y(this Vector3 a) => new(a.y, 1.0f, a.y);

        public static Vector3 z1y(this Vector3 a) => new(a.z, 1.0f, a.y);

        public static Vector3 _10y(this Vector3 a) => new(1.0f, 0.0f, a.y);

        public static Vector3 _00y(this Vector3 a) => new(0.0f, 0.0f, a.y);

        public static Vector3 x0y(this Vector3 a) => new(a.x, 0.0f, a.y);

        public static Vector3 y0y(this Vector3 a) => new(a.y, 0.0f, a.y);

        public static Vector3 z0y(this Vector3 a) => new(a.z, 0.0f, a.y);

        public static Vector3 _1xy(this Vector3 a) => new(1.0f, a.x, a.y);

        public static Vector3 _0xy(this Vector3 a) => new(0.0f, a.x, a.y);

        public static Vector3 xxy(this Vector3 a) => new(a.x, a.x, a.y);

        public static Vector3 yxy(this Vector3 a) => new(a.y, a.x, a.y);

        public static Vector3 zxy(this Vector3 a) => new(a.z, a.x, a.y);

        public static Vector3 _1yy(this Vector3 a) => new(1.0f, a.y, a.y);

        public static Vector3 _0yy(this Vector3 a) => new(0.0f, a.y, a.y);

        public static Vector3 xyy(this Vector3 a) => new(a.x, a.y, a.y);

        public static Vector3 yyy(this Vector3 a) => new(a.y, a.y, a.y);

        public static Vector3 zyy(this Vector3 a) => new(a.z, a.y, a.y);

        public static Vector3 _1zy(this Vector3 a) => new(1.0f, a.z, a.y);

        public static Vector3 _0zy(this Vector3 a) => new(0.0f, a.z, a.y);

        public static Vector3 xzy(this Vector3 a) => new(a.x, a.z, a.y);

        public static Vector3 yzy(this Vector3 a) => new(a.y, a.z, a.y);

        public static Vector3 zzy(this Vector3 a) => new(a.z, a.z, a.y);

        public static Vector3 _11z(this Vector3 a) => new(1.0f, 1.0f, a.z);

        public static Vector3 _01z(this Vector3 a) => new(0.0f, 1.0f, a.z);

        public static Vector3 x1z(this Vector3 a) => new(a.x, 1.0f, a.z);

        public static Vector3 y1z(this Vector3 a) => new(a.y, 1.0f, a.z);

        public static Vector3 z1z(this Vector3 a) => new(a.z, 1.0f, a.z);

        public static Vector3 _10z(this Vector3 a) => new(1.0f, 0.0f, a.z);

        public static Vector3 _00z(this Vector3 a) => new(0.0f, 0.0f, a.z);

        public static Vector3 x0z(this Vector3 a) => new(a.x, 0.0f, a.z);

        public static Vector3 y0z(this Vector3 a) => new(a.y, 0.0f, a.z);

        public static Vector3 z0z(this Vector3 a) => new(a.z, 0.0f, a.z);

        public static Vector3 _1xz(this Vector3 a) => new(1.0f, a.x, a.z);

        public static Vector3 _0xz(this Vector3 a) => new(0.0f, a.x, a.z);

        public static Vector3 xxz(this Vector3 a) => new(a.x, a.x, a.z);

        public static Vector3 yxz(this Vector3 a) => new(a.y, a.x, a.z);

        public static Vector3 zxz(this Vector3 a) => new(a.z, a.x, a.z);

        public static Vector3 _1yz(this Vector3 a) => new(1.0f, a.y, a.z);

        public static Vector3 _0yz(this Vector3 a) => new(0.0f, a.y, a.z);

        public static Vector3 xyz(this Vector3 a) => new(a.x, a.y, a.z);

        public static Vector3 yyz(this Vector3 a) => new(a.y, a.y, a.z);

        public static Vector3 zyz(this Vector3 a) => new(a.z, a.y, a.z);

        public static Vector3 _1zz(this Vector3 a) => new(1.0f, a.z, a.z);

        public static Vector3 _0zz(this Vector3 a) => new(0.0f, a.z, a.z);

        public static Vector3 xzz(this Vector3 a) => new(a.x, a.z, a.z);

        public static Vector3 yzz(this Vector3 a) => new(a.y, a.z, a.z);

        public static Vector3 zzz(this Vector3 a) => new(a.z, a.z, a.z);
    }
}
