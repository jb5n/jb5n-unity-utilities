using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace jb5n {

	public class CycleButton : MonoBehaviour {
		public Button leftButton;
		public Button rightButton;
		public TMP_Text label;
		public string[] options;
		// Wrap around at the start/end of the list instead of stopping
		public bool loop = true;
		public int selectedIndex = 0;
		public UnityEvent<int> onCycled;

		void Awake() {
			leftButton.onClick.AddListener(CycleLeft);
			rightButton.onClick.AddListener(CycleRight);
			Refresh();
		}

		void OnDestroy() {
			leftButton.onClick.RemoveListener(CycleLeft);
			rightButton.onClick.RemoveListener(CycleRight);
		}

		public void CycleLeft() {
			Cycle(-1);
		}

		public void CycleRight() {
			Cycle(1);
		}

		public void Cycle(int direction) {
			if (options.Length == 0) {
				return;
			}
			int newIndex = selectedIndex + direction;
			if (loop) {
				newIndex = (newIndex % options.Length + options.Length) % options.Length;
			}
			else {
				newIndex = Mathf.Clamp(newIndex, 0, options.Length - 1);
			}
			if (newIndex == selectedIndex) {
				return;
			}
			SetIndex(newIndex);
			onCycled.Invoke(selectedIndex);
		}

		// Doesn't fire onCycled, for initializing from saved settings etc.
		public void SetIndex(int index) {
			selectedIndex = index;
			Refresh();
		}

		public void SetOptions(string[] newOptions, int index = 0) {
			options = newOptions;
			SetIndex(index);
		}

		private void Refresh() {
			if (options.Length == 0) {
				label.text = "";
				return;
			}
			selectedIndex = Mathf.Clamp(selectedIndex, 0, options.Length - 1);
			label.text = options[selectedIndex];
			leftButton.interactable = loop || selectedIndex > 0;
			rightButton.interactable = loop || selectedIndex < options.Length - 1;
		}
	}

}
