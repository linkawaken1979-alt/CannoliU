using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChainManager : MonoBehaviour
{
	private class ChainPiece
	{
		private Transform connectedTransform;

		private Transform rendererTransform;

		private HingeJoint2D hinge;

		public ChainPiece(GameObject gameObject)
		{
			hinge = gameObject.GetComponent<HingeJoint2D>();
			connectedTransform = hinge.connectedBody.transform;
			if (connectedTransform.childCount > 0)
			{
				connectedTransform = connectedTransform.GetChild(0);
			}
			rendererTransform = gameObject.transform.GetChild(0);
		}

		public void Update()
		{
			if (!(rendererTransform != null))
			{
				return;
			}
			if (connectedTransform == null)
			{
				connectedTransform = hinge.connectedBody.transform;
				if (connectedTransform.childCount > 0)
				{
					connectedTransform = connectedTransform.GetChild(0);
				}
			}
			Vector3 vector = connectedTransform.TransformPoint(hinge.connectedAnchor);
			rendererTransform.localScale = new Vector3(1f, (rendererTransform.position - vector).magnitude * 2f, 1f);
		}

		public void Decouple(float destroyAfterSeconds)
		{
			rendererTransform.localScale = new Vector3(1f, 1f, 1f);
			Object.Destroy(hinge);
			Object.Destroy(hinge.gameObject, destroyAfterSeconds);
			hinge = null;
		}
	}

	public GameObject visualParent;

	public List<GameObject> pieces = new List<GameObject>();

	private List<ChainPiece> chainPieces = new List<ChainPiece>();

	private void Awake()
	{
		if (pieces == null)
		{
			pieces = new List<GameObject>();
		}
		for (int i = 0; i < pieces.Count - 1; i++)
		{
			GameObject gameObject = pieces[i];
			if (gameObject != null)
			{
				chainPieces.Add(new ChainPiece(gameObject));
			}
		}
	}

	public void PutChainToRest()
	{
		for (int i = 0; i < pieces.Count; i++)
		{
			GameObject gameObject = pieces[i];
			Transform transform = gameObject.transform;
			transform.localRotation = Quaternion.identity;
			Rigidbody2D rigidbody2D = gameObject.GetComponent<Rigidbody2D>();
			if (rigidbody2D != null)
			{
				rigidbody2D.velocity = Vector2.zero;
				rigidbody2D.angularVelocity = 0f;
			}
			HingeJoint2D component = gameObject.GetComponent<HingeJoint2D>();
			if (component != null)
			{
				Transform transform2 = component.connectedBody.transform;
				Vector3 vector = transform2.TransformPoint(component.connectedAnchor);
				Vector3 vector2 = transform.position - transform.TransformPoint(component.connectedAnchor);
				transform.position = vector - vector2 * 1.3f;
			}
		}
	}

	public IEnumerator DelayedRemoveChains(float delay)
	{
		yield return new WaitForSeconds(delay);
		RemoveChainInstantly();
	}

	public void RemoveChain(bool instantly)
	{
		if (instantly)
		{
			RemoveChainInstantly();
		}
		else
		{
			DecoupleChain();
		}
	}

	public void DecoupleChain()
	{
		if (visualParent != null)
		{
			Rigidbody2D rigidbody2D = visualParent.AddMissingComponent<Rigidbody2D>();
			rigidbody2D.velocity = new Vector2(Random.Range(-4f, 4f), Random.Range(-1f, 2f));
			rigidbody2D.angularVelocity = Random.Range(-700f, 700f);
			visualParent.GetComponent<Collider2D>().enabled = true;
			visualParent = null;
		}
		if (chainPieces.Count > 0)
		{
			chainPieces[0].Decouple(11f);
			chainPieces.RemoveAt(0);
		}
		StartCoroutine(DelayedRemoveChains(10f));
	}

	private void RemoveChainInstantly()
	{
		if (visualParent != null)
		{
			Object.Destroy(visualParent);
			visualParent = null;
		}
		for (int i = 0; i < pieces.Count; i++)
		{
			Object.Destroy(pieces[i]);
		}
		pieces.Clear();
		chainPieces.Clear();
	}

	public void RemovePieceFromChain(bool restChainAfter)
	{
		if (pieces.Count > 3)
		{
			GameObject gameObject = pieces[2];
			GameObject gameObject2 = pieces[1];
			gameObject.GetComponent<HingeJoint2D>().connectedBody = gameObject2.GetComponent<HingeJoint2D>().connectedBody;
			pieces.RemoveAt(1);
			Object.Destroy(gameObject2);
		}
		if (restChainAfter)
		{
			PutChainToRest();
		}
	}

	private void Update()
	{
		for (int i = 0; i < chainPieces.Count; i++)
		{
			chainPieces[i].Update();
		}
	}
}
