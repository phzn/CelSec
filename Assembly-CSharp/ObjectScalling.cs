using System;
using UnityEngine;
using UnityEngine.EventSystems;

// Token: 0x0200016A RID: 362
public class ObjectScalling : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler
{
	// Token: 0x06000998 RID: 2456 RVA: 0x000272DA File Offset: 0x000254DA
	private void Start()
	{
		this._currentScale = base.transform.localScale.x;
	}

	// Token: 0x06000999 RID: 2457 RVA: 0x000272F2 File Offset: 0x000254F2
	public void OnPointerDown(PointerEventData eventData)
	{
		if (Input.touchCount == 1)
		{
			this._isDragging = true;
		}
	}

	// Token: 0x0600099A RID: 2458 RVA: 0x00027303 File Offset: 0x00025503
	public void OnPointerUp(PointerEventData eventData)
	{
		this._isDragging = false;
	}

	// Token: 0x0600099B RID: 2459 RVA: 0x0002730C File Offset: 0x0002550C
	private void Update()
	{
		if (this._isDragging && Input.touchCount == 2)
		{
			base.transform.localScale = new Vector2(this._currentScale, this._currentScale);
			float num = Vector3.Distance(Input.GetTouch(0).position, Input.GetTouch(1).position);
			if (this._temp > num)
			{
				if (this._currentScale < this.minScale)
				{
					return;
				}
				this._currentScale -= Time.deltaTime * this._scalingRate;
			}
			else if (this._temp < num)
			{
				if (this._currentScale > this.maxScale)
				{
					return;
				}
				this._currentScale += Time.deltaTime * this._scalingRate;
			}
			this._temp = num;
		}
	}

	// Token: 0x0400081F RID: 2079
	private bool _isDragging;

	// Token: 0x04000820 RID: 2080
	private float _currentScale;

	// Token: 0x04000821 RID: 2081
	public float minScale;

	// Token: 0x04000822 RID: 2082
	public float maxScale;

	// Token: 0x04000823 RID: 2083
	private float _temp;

	// Token: 0x04000824 RID: 2084
	private float _scalingRate = 2f;
}
