// Ported from Inform 7, inter/index-module: Chapter 4/Spatial Geometry.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Index;

/// <summary>A vector in the three-dimensional integer lattice (upstream's <c>vector</c>).</summary>
public struct Vector(int x, int y, int z)
{
    public int X = x, Y = y, Z = z;
}

/// <summary>
/// The tightest bounding box around a finite number of lattice points, of size
/// <see cref="Population"/>; when that is 0 the corners are at the origin (upstream's
/// <c>cuboid</c>).
/// </summary>
public struct Cuboid
{
    public int Population;
    public Vector Corner0;
    public Vector Corner1;
}

/// <summary>Vectors and cuboids in the integer lattice (upstream's <c>Geometry::</c>).</summary>
public static class Geometry
{
    public static readonly Vector ZeroVector = new(0, 0, 0);

    public static readonly Vector NVector = new(0, 1, 0);
    public static readonly Vector NEVector = new(1, 1, 0);
    public static readonly Vector NWVector = new(-1, 1, 0);
    public static readonly Vector SVector = new(0, -1, 0);
    public static readonly Vector SEVector = new(1, -1, 0);
    public static readonly Vector SWVector = new(-1, -1, 0);
    public static readonly Vector EVector = new(1, 0, 0);
    public static readonly Vector WVector = new(-1, 0, 0);
    public static readonly Vector UVector = new(0, 0, 1);
    public static readonly Vector DVector = new(0, 0, -1);

    public static Vector Zero() => ZeroVector;

    public static Vector Vec(int x, int y, int z) => new(x, y, z);

    public static bool VecEq(Vector U, Vector V) => U.X == V.X && U.Y == V.Y && U.Z == V.Z;

    /// <summary>True if the vector lies in the x-y plane.</summary>
    public static bool VecLateral(Vector V) => !(V.X == 0 && V.Y == 0);

    public static Vector VecPlus(Vector U, Vector V) => new(U.X + V.X, U.Y + V.Y, U.Z + V.Z);

    public static Vector VecMinus(Vector U, Vector V) => new(U.X - V.X, U.Y - V.Y, U.Z - V.Z);

    public static Vector VecNegate(Vector V) => new(-V.X, -V.Y, -V.Z);

    public static Vector VecScale(int lambda, Vector V) => new(lambda * V.X, lambda * V.Y, lambda * V.Z);

    public static int VecLengthSquared(Vector V) => V.X * V.X + V.Y * V.Y + V.Z * V.Z;

    public static float VecLength(Vector V) => (float)Math.Sqrt(VecLengthSquared(V));

    /// <summary>
    /// The squared length of the difference of the unit vectors in the directions of
    /// <paramref name="E"/> and <paramref name="D"/>, computed in single precision as
    /// upstream computes it.
    /// </summary>
    public static float VecAngularSeparation(Vector E, Vector D)
    {
        var eDistance = VecLength(E);
        float uex = E.X / eDistance, uey = E.Y / eDistance, uez = E.Z / eDistance;
        var dDistance = VecLength(D);
        float udx = D.X / dDistance, udy = D.Y / dDistance, udz = D.Z / dDistance;
        return (uex - udx) * (uex - udx) + (uey - udy) * (uey - udy) + (uez - udz) * (uez - udz);
    }

    public static Cuboid EmptyCuboid() => new() { Population = 0, Corner0 = ZeroVector, Corner1 = ZeroVector };

    public static void AdjustCuboid(ref Cuboid C, Vector V)
    {
        if (C.Population++ == 0)
        {
            C.Corner0 = V; C.Corner1 = V;
        }
        else
        {
            if (V.X < C.Corner0.X) C.Corner0.X = V.X;
            if (V.X > C.Corner1.X) C.Corner1.X = V.X;
            if (V.Y < C.Corner0.Y) C.Corner0.Y = V.Y;
            if (V.Y > C.Corner1.Y) C.Corner1.Y = V.Y;
            if (V.Z < C.Corner0.Z) C.Corner0.Z = V.Z;
            if (V.Z > C.Corner1.Z) C.Corner1.Z = V.Z;
        }
    }

    /// <summary>Expands <paramref name="C"/> minimally so that it contains <paramref name="X"/>.</summary>
    public static void MergeCuboid(ref Cuboid C, Cuboid X)
    {
        if (X.Population > 0)
        {
            if (C.Population == 0)
            {
                C = X;
            }
            else
            {
                AdjustCuboid(ref C, X.Corner0);
                AdjustCuboid(ref C, X.Corner1);
                C.Population += X.Population - 2;
            }
        }
    }

    public static void CuboidTranslate(ref Cuboid C, Vector D)
    {
        if (C.Population > 0)
        {
            C.Corner0 = VecPlus(C.Corner0, D);
            C.Corner1 = VecPlus(C.Corner1, D);
        }
    }

    public static bool WithinCuboid(Vector P, Cuboid C)
    {
        if (C.Population == 0) return false;
        if (P.X < C.Corner0.X) return false;
        if (P.X > C.Corner1.X) return false;
        if (P.Y < C.Corner0.Y) return false;
        if (P.Y > C.Corner1.Y) return false;
        if (P.Z < C.Corner0.Z) return false;
        if (P.Z > C.Corner1.Z) return false;
        return true;
    }

    /// <summary>The index of a point in an array over the cuboid, or -1 if it lies outside.</summary>
    public static int CuboidIndex(Vector P, Cuboid C)
    {
        if (WithinCuboid(P, C) == false) return -1;
        var O = VecMinus(P, C.Corner0);
        var width = C.Corner1.X - C.Corner0.X + 1;
        var height = C.Corner1.Y - C.Corner0.Y + 1;
        return O.X + O.Y * width + O.Z * width * height;
    }

    public static int CuboidVolume(Cuboid C)
    {
        if (C.Population == 0) return 0;
        var width = C.Corner1.X - C.Corner0.X + 1;
        var height = C.Corner1.Y - C.Corner0.Y + 1;
        var depth = C.Corner1.Z - C.Corner0.Z + 1;
        return width * height * depth;
    }

    /// <summary>Adjusts a cuboid to contain a point, giving it some extra room.</summary>
    public static void ThickenCuboid(ref Cuboid C, Vector V, Vector S)
    {
        if (C.Population++ == 0)
        {
            C.Corner0 = VecMinus(V, S);
            C.Corner1 = VecPlus(V, S);
        }
        else
        {
            if (V.X < C.Corner0.X) C.Corner0.X = V.X - S.X;
            if (V.X > C.Corner1.X) C.Corner1.X = V.X + S.X;
            if (V.Y < C.Corner0.Y) C.Corner0.Y = V.Y - S.Y;
            if (V.Y > C.Corner1.Y) C.Corner1.Y = V.Y + S.Y;
            if (V.Z < C.Corner0.Z) C.Corner0.Z = V.Z - S.Z;
            if (V.Z > C.Corner1.Z) C.Corner1.Z = V.Z + S.Z;
        }
    }
}
