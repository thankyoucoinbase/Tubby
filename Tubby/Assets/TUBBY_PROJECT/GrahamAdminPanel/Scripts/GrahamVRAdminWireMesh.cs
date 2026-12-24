using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace GrahamVR.Admin
{
	public static class GrahamVRAdminWireMesh
	{
		private struct PositionKey
		{
			public int x;

			public int y;

			public int z;
		}

		private sealed class PositionComparer : IEqualityComparer<PositionKey>
		{
			public bool Equals(PositionKey a, PositionKey b)
			{
				// Rebuilt from native code (token 0x0600115F, RVA 0x3074E4C)
				return a.x == b.x && a.y == b.y && a.z == b.z;
			}

			public int GetHashCode(PositionKey k)
			{
				// Rebuilt from native code (token 0x06001160, RVA 0x3074E5C)
				return (k.z * 0x4F9FFB7 ^ k.x * 0x466F45D) ^ k.y * 0x127409F;
			}
		}

		public const float DefaultCreaseAngle = 25f;

		public static bool CanRead(Mesh mesh)
		{
			// Rebuilt from native code (token 0x0600115B, RVA 0x3073998)
			bool flag;
			if (mesh != null) {
				if (!mesh.isReadable) {
					if (UnityEngine.Application.isEditor) {
						flag = !UnityEngine.Application.isPlaying;
						return flag;
					}
				} else {
					flag = true;
					return flag;
				}
			}
			flag = false;
			return flag;
		}

		public static Mesh Build(Mesh source, float creaseAngle = 25f)
		{
			// Rebuilt from native code (token 0x0600115C, RVA 0x3073A74)
			if (source == null)
			{
				return null;
			}
			Vector3[] positions = source.vertices;
			Vector3[] normals = source.normals;
			BoneWeight[] boneWeights = source.boneWeights;
			int sourceCount = positions.Length;
			if (sourceCount == 0)
			{
				return null;
			}
			var triangles = new List<int>();
			var subMesh = new List<int>();
			for (int i = 0; i < source.subMeshCount; i++)
			{
				if (source.GetTopology(i) == MeshTopology.Triangles)
				{
					subMesh.Clear();
					source.GetTriangles(subMesh, i);
					triangles.AddRange(subMesh);
				}
			}
			int triangleCount = triangles.Count / 3;
			if (triangleCount == 0)
			{
				return null;
			}
			bool[] hidden = FindHiddenEdges(positions, triangles, triangleCount, creaseAngle);
			bool hasNormals = normals != null && normals.Length == sourceCount;
			bool hasWeights = boneWeights != null && boneWeights.Length == sourceCount;
			int vertexCount = triangleCount * 3;
			var outPositions = new Vector3[vertexCount];
			Vector3[] outNormals = hasNormals ? new Vector3[vertexCount] : null;
			var colors = new Color32[vertexCount];
			BoneWeight[] outWeights = hasWeights ? new BoneWeight[vertexCount] : null;
			var indices = new int[vertexCount];
			var map = new int[vertexCount];
			for (int t = 0; t < triangleCount; t++)
			{
				byte seed = (byte)((uint)t * 2654435761u >> 24);
				for (int k = 0; k < 3; k++)
				{
					int v = t * 3 + k;
					int src = triangles[v];
					map[v] = src;
					outPositions[v] = positions[src];
					if (hasNormals)
					{
						outNormals[v] = normals[src];
					}
					if (hasWeights)
					{
						outWeights[v] = boneWeights[src];
					}
					// Each corner owns one channel; a hidden edge keeps the channel of its opposite corner lit.
					colors[v] = new Color32(
						(byte)(k == 0 || hidden[t * 3] ? 255 : 0),
						(byte)(k == 1 || hidden[t * 3 + 1] ? 255 : 0),
						(byte)(k == 2 || hidden[t * 3 + 2] ? 255 : 0),
						seed);
					indices[v] = v;
				}
			}
			var mesh = new Mesh
			{
				name = source.name + " (wire)",
				indexFormat = triangles.Count > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16,
				vertices = outPositions
			};
			if (hasNormals)
			{
				mesh.normals = outNormals;
			}
			mesh.colors32 = colors;
			if (hasWeights)
			{
				mesh.boneWeights = outWeights;
				mesh.bindposes = source.bindposes;
			}
			mesh.subMeshCount = 1;
			mesh.SetIndices(indices, MeshTopology.Triangles, 0, false);
			CopyBlendShapes(source, mesh, map, sourceCount);
			mesh.bounds = source.bounds;
			return mesh;
		}

		private static bool[] FindHiddenEdges(Vector3[] positions, List<int> triangles, int triangleCount, float creaseAngle)
		{
			// Rebuilt from native code (token 0x0600115D, RVA 0x3074194)
			var hidden = new bool[triangleCount * 3];
			if (creaseAngle <= 0f)
			{
				return hidden;
			}
			var welded = new Dictionary<PositionKey, int>(positions.Length, new PositionComparer());
			var ids = new int[positions.Length];
			for (int i = 0; i < positions.Length; i++)
			{
				Vector3 p = positions[i];
				var key = new PositionKey
				{
					x = Mathf.RoundToInt(p.x * 10000f),
					y = Mathf.RoundToInt(p.y * 10000f),
					z = Mathf.RoundToInt(p.z * 10000f)
				};
				if (!welded.TryGetValue(key, out int id))
				{
					id = welded.Count;
					welded.Add(key, id);
				}
				ids[i] = id;
			}
			var faceNormals = new Vector3[triangleCount];
			var longest = new int[triangleCount];
			for (int t = 0; t < triangleCount; t++)
			{
				Vector3 p0 = positions[triangles[t * 3]];
				Vector3 p1 = positions[triangles[t * 3 + 1]];
				Vector3 p2 = positions[triangles[t * 3 + 2]];
				faceNormals[t] = Vector3.Cross(p1 - p0, p2 - p0).normalized;
				float d0 = (p1 - p2).sqrMagnitude;
				float d1 = (p2 - p0).sqrMagnitude;
				float d2 = (p0 - p1).sqrMagnitude;
				longest[t] = d0 >= d1 && d0 >= d2 ? 0 : (d1 >= d2 ? 1 : 2);
			}
			float cos = Mathf.Cos(creaseAngle * Mathf.Deg2Rad);
			var edges = new Dictionary<long, int>(triangleCount * 2);
			for (int t = 0; t < triangleCount; t++)
			{
				for (int k = 0; k < 3; k++)
				{
					int a = ids[triangles[t * 3 + (k == 2 ? 0 : k + 1)]];
					int b = ids[triangles[t * 3 + (k + 2) % 3]];
					long key = a < b ? ((long)a << 32) | (uint)b : ((long)b << 32) | (uint)a;
					if (!edges.TryGetValue(key, out int other))
					{
						edges.Add(key, t * 3 + k);
					}
					else if (other >= 0)
					{
						edges[key] = -1;
						// Hide the diagonal shared by two coplanar triangles when it is the longest edge of both.
						if (k == longest[t] && longest[other / 3] == other % 3 && Vector3.Dot(faceNormals[t], faceNormals[other / 3]) >= cos)
						{
							hidden[t * 3 + k] = true;
							hidden[other] = true;
						}
					}
				}
			}
			return hidden;
		}

		private static void CopyBlendShapes(Mesh source, Mesh target, int[] map, int sourceCount)
		{
			// Rebuilt from native code (token 0x0600115E, RVA 0x3074BD8)
			int shapeCount = source.blendShapeCount;
			if (shapeCount == 0)
			{
				return;
			}
			var deltaVertices = new Vector3[sourceCount];
			var deltaNormals = new Vector3[sourceCount];
			var deltaTangents = new Vector3[sourceCount];
			var outVertices = new Vector3[map.Length];
			var outNormals = new Vector3[map.Length];
			for (int shape = 0; shape < shapeCount; shape++)
			{
				string name = source.GetBlendShapeName(shape);
				int frameCount = source.GetBlendShapeFrameCount(shape);
				for (int frame = 0; frame < frameCount; frame++)
				{
					source.GetBlendShapeFrameVertices(shape, frame, deltaVertices, deltaNormals, deltaTangents);
					for (int i = 0; i < map.Length; i++)
					{
						outVertices[i] = deltaVertices[map[i]];
						outNormals[i] = deltaNormals[map[i]];
					}
					target.AddBlendShapeFrame(name, source.GetBlendShapeFrameWeight(shape, frame), outVertices, outNormals, null);
				}
			}
		}
	}
}
