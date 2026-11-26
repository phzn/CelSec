using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.InputSystem.Utilities;

namespace UnityEngine.InputSystem
{
	// Token: 0x02000185 RID: 389
	public class PlayerInputActions : IInputActionCollection2, IInputActionCollection, IEnumerable<InputAction>, IEnumerable, IDisposable
	{
		// Token: 0x1700017E RID: 382
		// (get) Token: 0x06000A0D RID: 2573 RVA: 0x0002A078 File Offset: 0x00028278
		public InputActionAsset asset { get; }

		// Token: 0x06000A0E RID: 2574 RVA: 0x0002A080 File Offset: 0x00028280
		public PlayerInputActions()
		{
			this.asset = InputActionAsset.FromJson("{\r\n    \"name\": \"PlayerInputActions\",\r\n    \"maps\": [\r\n        {\r\n            \"name\": \"Gameplay\",\r\n            \"id\": \"df70fa95-8a34-4494-b137-73ab6b9c7d37\",\r\n            \"actions\": [\r\n                {\r\n                    \"name\": \"Movement\",\r\n                    \"type\": \"Value\",\r\n                    \"id\": \"c60fd497-2c2a-4240-87f9-7a77ca887fe1\",\r\n                    \"expectedControlType\": \"Vector2\",\r\n                    \"processors\": \"\",\r\n                    \"interactions\": \"\",\r\n                    \"initialStateCheck\": true\r\n                },\r\n                {\r\n                    \"name\": \"AimPosition\",\r\n                    \"type\": \"Value\",\r\n                    \"id\": \"da883a02-d107-4e1c-a026-6043e00d5bec\",\r\n                    \"expectedControlType\": \"Vector2\",\r\n                    \"processors\": \"\",\r\n                    \"interactions\": \"\",\r\n                    \"initialStateCheck\": true\r\n                },\r\n                {\r\n                    \"name\": \"AimDirection\",\r\n                    \"type\": \"Button\",\r\n                    \"id\": \"81753d1b-95e1-4578-b492-979d69cfc55f\",\r\n                    \"expectedControlType\": \"Button\",\r\n                    \"processors\": \"\",\r\n                    \"interactions\": \"\",\r\n                    \"initialStateCheck\": false\r\n                },\r\n                {\r\n                    \"name\": \"Fire\",\r\n                    \"type\": \"Button\",\r\n                    \"id\": \"45e4ff65-6345-4aea-9fb2-a7fce007c68c\",\r\n                    \"expectedControlType\": \"Button\",\r\n                    \"processors\": \"\",\r\n                    \"interactions\": \"\",\r\n                    \"initialStateCheck\": false\r\n                },\r\n                {\r\n                    \"name\": \"Reload\",\r\n                    \"type\": \"Button\",\r\n                    \"id\": \"4e5d23dc-a854-42f5-85e9-78f307732743\",\r\n                    \"expectedControlType\": \"Button\",\r\n                    \"processors\": \"\",\r\n                    \"interactions\": \"\",\r\n                    \"initialStateCheck\": false\r\n                },\r\n                {\r\n                    \"name\": \"Sprint\",\r\n                    \"type\": \"Button\",\r\n                    \"id\": \"e8fa1441-2f66-45b2-9f58-fafbebe4f4f0\",\r\n                    \"expectedControlType\": \"Button\",\r\n                    \"processors\": \"\",\r\n                    \"interactions\": \"\",\r\n                    \"initialStateCheck\": false\r\n                },\r\n                {\r\n                    \"name\": \"Interact\",\r\n                    \"type\": \"Button\",\r\n                    \"id\": \"82ce0f2a-a4e4-432c-abdd-81fe3b5e26c1\",\r\n                    \"expectedControlType\": \"Button\",\r\n                    \"processors\": \"\",\r\n                    \"interactions\": \"\",\r\n                    \"initialStateCheck\": false\r\n                },\r\n                {\r\n                    \"name\": \"Surrender\",\r\n                    \"type\": \"Button\",\r\n                    \"id\": \"69b6cd67-a74d-409e-9f11-629f6fb124ea\",\r\n                    \"expectedControlType\": \"Button\",\r\n                    \"processors\": \"\",\r\n                    \"interactions\": \"\",\r\n                    \"initialStateCheck\": false\r\n                },\r\n                {\r\n                    \"name\": \"Jump\",\r\n                    \"type\": \"Button\",\r\n                    \"id\": \"2ecdf387-c0f3-44ed-9585-d54aee45e157\",\r\n                    \"expectedControlType\": \"Button\",\r\n                    \"processors\": \"\",\r\n                    \"interactions\": \"\",\r\n                    \"initialStateCheck\": false\r\n                },\r\n                {\r\n                    \"name\": \"SwitchWeapons\",\r\n                    \"type\": \"Button\",\r\n                    \"id\": \"12d4e4f6-07c3-40f5-87bc-652959d5e537\",\r\n                    \"expectedControlType\": \"Button\",\r\n                    \"processors\": \"\",\r\n                    \"interactions\": \"\",\r\n                    \"initialStateCheck\": false\r\n                },\r\n                {\r\n                    \"name\": \"ToggleZoom\",\r\n                    \"type\": \"Button\",\r\n                    \"id\": \"e69f8b89-dfda-4b62-af47-144dd1004738\",\r\n                    \"expectedControlType\": \"Button\",\r\n                    \"processors\": \"\",\r\n                    \"interactions\": \"\",\r\n                    \"initialStateCheck\": false\r\n                },\r\n                {\r\n                    \"name\": \"DebugAddGems\",\r\n                    \"type\": \"Button\",\r\n                    \"id\": \"63b148a5-37f7-4324-843b-d07178592e9f\",\r\n                    \"expectedControlType\": \"Button\",\r\n                    \"processors\": \"\",\r\n                    \"interactions\": \"\",\r\n                    \"initialStateCheck\": false\r\n                },\r\n                {\r\n                    \"name\": \"SkipWaveWait\",\r\n                    \"type\": \"Button\",\r\n                    \"id\": \"c7e49c65-a676-41a9-8dfa-40d548e0f800\",\r\n                    \"expectedControlType\": \"Button\",\r\n                    \"processors\": \"\",\r\n                    \"interactions\": \"\",\r\n                    \"initialStateCheck\": false\r\n                },\r\n                {\r\n                    \"name\": \"SelectWeaponType1\",\r\n                    \"type\": \"Button\",\r\n                    \"id\": \"6ba801a9-d446-4e95-bcea-18e7b4d27aa0\",\r\n                    \"expectedControlType\": \"Button\",\r\n                    \"processors\": \"\",\r\n                    \"interactions\": \"\",\r\n                    \"initialStateCheck\": false\r\n                },\r\n                {\r\n                    \"name\": \"SelectWeaponType2\",\r\n                    \"type\": \"Button\",\r\n                    \"id\": \"6f3fe08a-348f-49a8-b462-73ff766227a2\",\r\n                    \"expectedControlType\": \"Button\",\r\n                    \"processors\": \"\",\r\n                    \"interactions\": \"\",\r\n                    \"initialStateCheck\": false\r\n                },\r\n                {\r\n                    \"name\": \"SelectWeaponType3\",\r\n                    \"type\": \"Button\",\r\n                    \"id\": \"103aef83-4f25-428d-92f0-a1a1b43047a1\",\r\n                    \"expectedControlType\": \"Button\",\r\n                    \"processors\": \"\",\r\n                    \"interactions\": \"\",\r\n                    \"initialStateCheck\": false\r\n                },\r\n                {\r\n                    \"name\": \"SelectWeaponType4\",\r\n                    \"type\": \"Button\",\r\n                    \"id\": \"6349a0b8-4f34-4daf-b947-f058898badff\",\r\n                    \"expectedControlType\": \"Button\",\r\n                    \"processors\": \"\",\r\n                    \"interactions\": \"\",\r\n                    \"initialStateCheck\": false\r\n                },\r\n                {\r\n                    \"name\": \"SelectWeaponType5\",\r\n                    \"type\": \"Button\",\r\n                    \"id\": \"b27917b2-8d84-40a4-ab5e-5e53edfb6122\",\r\n                    \"expectedControlType\": \"Button\",\r\n                    \"processors\": \"\",\r\n                    \"interactions\": \"\",\r\n                    \"initialStateCheck\": false\r\n                },\r\n                {\r\n                    \"name\": \"SelectWeaponType6\",\r\n                    \"type\": \"Button\",\r\n                    \"id\": \"94354fd6-1541-4caa-88d4-9a002b314f40\",\r\n                    \"expectedControlType\": \"Button\",\r\n                    \"processors\": \"\",\r\n                    \"interactions\": \"\",\r\n                    \"initialStateCheck\": false\r\n                },\r\n                {\r\n                    \"name\": \"SelectWeaponType7\",\r\n                    \"type\": \"Button\",\r\n                    \"id\": \"22f78ee3-7581-46e9-b3ee-ad8b0c9322e6\",\r\n                    \"expectedControlType\": \"Button\",\r\n                    \"processors\": \"\",\r\n                    \"interactions\": \"\",\r\n                    \"initialStateCheck\": false\r\n                },\r\n                {\r\n                    \"name\": \"SelectWeaponType8\",\r\n                    \"type\": \"Button\",\r\n                    \"id\": \"a61bfc46-f220-46a2-824b-4224cd79e041\",\r\n                    \"expectedControlType\": \"Button\",\r\n                    \"processors\": \"\",\r\n                    \"interactions\": \"\",\r\n                    \"initialStateCheck\": false\r\n                },\r\n                {\r\n                    \"name\": \"SelectWeaponType9\",\r\n                    \"type\": \"Button\",\r\n                    \"id\": \"0124fc8d-e2c3-4ea6-9d36-e5e372ec7ee1\",\r\n                    \"expectedControlType\": \"Button\",\r\n                    \"processors\": \"\",\r\n                    \"interactions\": \"\",\r\n                    \"initialStateCheck\": false\r\n                },\r\n                {\r\n                    \"name\": \"IncrementWeaponType\",\r\n                    \"type\": \"Button\",\r\n                    \"id\": \"bbad32a4-55ad-4950-b1e3-90ace5101ea5\",\r\n                    \"expectedControlType\": \"Button\",\r\n                    \"processors\": \"\",\r\n                    \"interactions\": \"\",\r\n                    \"initialStateCheck\": false\r\n                },\r\n                {\r\n                    \"name\": \"DecrementWeaponType\",\r\n                    \"type\": \"Button\",\r\n                    \"id\": \"81dbe4d6-2efc-484f-b856-ae0dbbc40661\",\r\n                    \"expectedControlType\": \"Button\",\r\n                    \"processors\": \"\",\r\n                    \"interactions\": \"\",\r\n                    \"initialStateCheck\": false\r\n                },\r\n                {\r\n                    \"name\": \"IncrementWeaponSlotIndex\",\r\n                    \"type\": \"Button\",\r\n                    \"id\": \"deea92ff-913a-4e85-bfb2-746a786842f5\",\r\n                    \"expectedControlType\": \"Button\",\r\n                    \"processors\": \"\",\r\n                    \"interactions\": \"\",\r\n                    \"initialStateCheck\": false\r\n                },\r\n                {\r\n                    \"name\": \"DecrementWeaponSlotIndex\",\r\n                    \"type\": \"Button\",\r\n                    \"id\": \"72d5bad4-489d-444b-96de-d623850a7e42\",\r\n                    \"expectedControlType\": \"Button\",\r\n                    \"processors\": \"\",\r\n                    \"interactions\": \"\",\r\n                    \"initialStateCheck\": false\r\n                },\r\n                {\r\n                    \"name\": \"ToggleFlashlight\",\r\n                    \"type\": \"Button\",\r\n                    \"id\": \"0250e2d4-0706-4560-99c5-4449b80d74bf\",\r\n                    \"expectedControlType\": \"Button\",\r\n                    \"processors\": \"\",\r\n                    \"interactions\": \"\",\r\n                    \"initialStateCheck\": false\r\n                },\r\n                {\r\n                    \"name\": \"IncrementWeapon\",\r\n                    \"type\": \"Button\",\r\n                    \"id\": \"6772dc9d-872f-4a89-b7cb-4cace6e80fb5\",\r\n                    \"expectedControlType\": \"Button\",\r\n                    \"processors\": \"\",\r\n                    \"interactions\": \"\",\r\n                    \"initialStateCheck\": false\r\n                },\r\n                {\r\n                    \"name\": \"DecrementWeapon\",\r\n                    \"type\": \"Button\",\r\n                    \"id\": \"7a4061c1-e38f-45e1-a0e9-526c5db0705a\",\r\n                    \"expectedControlType\": \"Button\",\r\n                    \"processors\": \"\",\r\n                    \"interactions\": \"\",\r\n                    \"initialStateCheck\": false\r\n                }\r\n            ],\r\n            \"bindings\": [\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"a6c4b49b-95ad-404c-87e9-3a133ca39665\",\r\n                    \"path\": \"<Keyboard>/e\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Keyboard&Mouse\",\r\n                    \"action\": \"Interact\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"b81b27dc-b05f-46ca-b5e8-cd7364409eb8\",\r\n                    \"path\": \"<Gamepad>/buttonWest\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Keyboard&Mouse\",\r\n                    \"action\": \"Interact\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"319e3462-4b7b-435b-bac8-b497f431d744\",\r\n                    \"path\": \"<Keyboard>/z\",\r\n                    \"interactions\": \"Hold\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Keyboard&Mouse\",\r\n                    \"action\": \"Surrender\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"342d3a09-1f7b-47ce-82b3-931f4202bfb5\",\r\n                    \"path\": \"<Gamepad>/buttonNorth\",\r\n                    \"interactions\": \"Hold\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Keyboard&Mouse\",\r\n                    \"action\": \"Surrender\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"a77feed2-d10f-43ff-ae38-4b00cf99b1e9\",\r\n                    \"path\": \"<Keyboard>/space\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Keyboard&Mouse\",\r\n                    \"action\": \"Jump\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"5dfbbc46-ec89-44ab-8981-c640aac624fb\",\r\n                    \"path\": \"<Gamepad>/buttonSouth\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Keyboard&Mouse\",\r\n                    \"action\": \"Jump\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"7d18228b-942f-4627-9e58-a4d126496ca6\",\r\n                    \"path\": \"<Keyboard>/upArrow\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"\",\r\n                    \"action\": \"Jump\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"fe189214-a2b5-46b4-82e0-32f7dadb6ded\",\r\n                    \"path\": \"<Gamepad>/leftStick\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"StickDeadzone\",\r\n                    \"groups\": \"Keyboard&Mouse\",\r\n                    \"action\": \"Movement\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"2D Vector\",\r\n                    \"id\": \"ff811205-bb41-4a37-b12d-7fc5c83848d6\",\r\n                    \"path\": \"2DVector\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"\",\r\n                    \"action\": \"Movement\",\r\n                    \"isComposite\": true,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"up\",\r\n                    \"id\": \"782a0cfd-7c02-4d6f-854a-570eaa178e76\",\r\n                    \"path\": \"<Keyboard>/w\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Keyboard&Mouse\",\r\n                    \"action\": \"Movement\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": true\r\n                },\r\n                {\r\n                    \"name\": \"down\",\r\n                    \"id\": \"5cc4b9cc-59b2-43f6-a4ba-6d67dfc99c36\",\r\n                    \"path\": \"<Keyboard>/s\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Keyboard&Mouse\",\r\n                    \"action\": \"Movement\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": true\r\n                },\r\n                {\r\n                    \"name\": \"left\",\r\n                    \"id\": \"e639d57a-b2c0-433d-b97e-d2de207f83f0\",\r\n                    \"path\": \"<Keyboard>/a\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Keyboard&Mouse\",\r\n                    \"action\": \"Movement\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": true\r\n                },\r\n                {\r\n                    \"name\": \"right\",\r\n                    \"id\": \"f131180a-8c72-4dad-a53a-096b7380cf16\",\r\n                    \"path\": \"<Keyboard>/d\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Keyboard&Mouse\",\r\n                    \"action\": \"Movement\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": true\r\n                },\r\n                {\r\n                    \"name\": \"2D Vector\",\r\n                    \"id\": \"0bfc4e72-3094-4c77-8814-88559d7788c8\",\r\n                    \"path\": \"2DVector\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"\",\r\n                    \"action\": \"Movement\",\r\n                    \"isComposite\": true,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"up\",\r\n                    \"id\": \"82135c72-e68c-4fa1-9db2-09654b11b018\",\r\n                    \"path\": \"<Keyboard>/upArrow\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"\",\r\n                    \"action\": \"Movement\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": true\r\n                },\r\n                {\r\n                    \"name\": \"down\",\r\n                    \"id\": \"e4b022ab-2812-4c8a-9dfd-fef2f4d193a9\",\r\n                    \"path\": \"<Keyboard>/downArrow\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"\",\r\n                    \"action\": \"Movement\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": true\r\n                },\r\n                {\r\n                    \"name\": \"left\",\r\n                    \"id\": \"381d75a9-da6b-4efb-bf64-f20566a11201\",\r\n                    \"path\": \"<Keyboard>/leftArrow\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"\",\r\n                    \"action\": \"Movement\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": true\r\n                },\r\n                {\r\n                    \"name\": \"right\",\r\n                    \"id\": \"53e66832-dcf2-4103-b25b-88ee3066a592\",\r\n                    \"path\": \"<Keyboard>/rightArrow\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"\",\r\n                    \"action\": \"Movement\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": true\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"4e8cefd1-80e8-4c1a-aefe-7feac251c3dd\",\r\n                    \"path\": \"<Mouse>/position\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Keyboard&Mouse\",\r\n                    \"action\": \"AimPosition\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"e7b7a04c-38d2-4c16-93c6-3cc5fc76f2de\",\r\n                    \"path\": \"<Mouse>/leftButton\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Keyboard&Mouse\",\r\n                    \"action\": \"Fire\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\":[...string is too long...]");
			this.m_Gameplay = this.asset.FindActionMap("Gameplay", true);
			this.m_Gameplay_Movement = this.m_Gameplay.FindAction("Movement", true);
			this.m_Gameplay_AimPosition = this.m_Gameplay.FindAction("AimPosition", true);
			this.m_Gameplay_AimDirection = this.m_Gameplay.FindAction("AimDirection", true);
			this.m_Gameplay_Fire = this.m_Gameplay.FindAction("Fire", true);
			this.m_Gameplay_Reload = this.m_Gameplay.FindAction("Reload", true);
			this.m_Gameplay_Sprint = this.m_Gameplay.FindAction("Sprint", true);
			this.m_Gameplay_Interact = this.m_Gameplay.FindAction("Interact", true);
			this.m_Gameplay_Surrender = this.m_Gameplay.FindAction("Surrender", true);
			this.m_Gameplay_Jump = this.m_Gameplay.FindAction("Jump", true);
			this.m_Gameplay_SwitchWeapons = this.m_Gameplay.FindAction("SwitchWeapons", true);
			this.m_Gameplay_ToggleZoom = this.m_Gameplay.FindAction("ToggleZoom", true);
			this.m_Gameplay_DebugAddGems = this.m_Gameplay.FindAction("DebugAddGems", true);
			this.m_Gameplay_SkipWaveWait = this.m_Gameplay.FindAction("SkipWaveWait", true);
			this.m_Gameplay_SelectWeaponType1 = this.m_Gameplay.FindAction("SelectWeaponType1", true);
			this.m_Gameplay_SelectWeaponType2 = this.m_Gameplay.FindAction("SelectWeaponType2", true);
			this.m_Gameplay_SelectWeaponType3 = this.m_Gameplay.FindAction("SelectWeaponType3", true);
			this.m_Gameplay_SelectWeaponType4 = this.m_Gameplay.FindAction("SelectWeaponType4", true);
			this.m_Gameplay_SelectWeaponType5 = this.m_Gameplay.FindAction("SelectWeaponType5", true);
			this.m_Gameplay_SelectWeaponType6 = this.m_Gameplay.FindAction("SelectWeaponType6", true);
			this.m_Gameplay_SelectWeaponType7 = this.m_Gameplay.FindAction("SelectWeaponType7", true);
			this.m_Gameplay_SelectWeaponType8 = this.m_Gameplay.FindAction("SelectWeaponType8", true);
			this.m_Gameplay_SelectWeaponType9 = this.m_Gameplay.FindAction("SelectWeaponType9", true);
			this.m_Gameplay_IncrementWeaponType = this.m_Gameplay.FindAction("IncrementWeaponType", true);
			this.m_Gameplay_DecrementWeaponType = this.m_Gameplay.FindAction("DecrementWeaponType", true);
			this.m_Gameplay_IncrementWeaponSlotIndex = this.m_Gameplay.FindAction("IncrementWeaponSlotIndex", true);
			this.m_Gameplay_DecrementWeaponSlotIndex = this.m_Gameplay.FindAction("DecrementWeaponSlotIndex", true);
			this.m_Gameplay_ToggleFlashlight = this.m_Gameplay.FindAction("ToggleFlashlight", true);
			this.m_Gameplay_IncrementWeapon = this.m_Gameplay.FindAction("IncrementWeapon", true);
			this.m_Gameplay_DecrementWeapon = this.m_Gameplay.FindAction("DecrementWeapon", true);
			this.m_UI = this.asset.FindActionMap("UI", true);
			this.m_UI_Pause = this.m_UI.FindAction("Pause", true);
			this.m_UI_Point = this.m_UI.FindAction("Point", true);
			this.m_UI_Click = this.m_UI.FindAction("Click", true);
			this.m_UI_ScrollWheel = this.m_UI.FindAction("ScrollWheel", true);
			this.m_UI_RightClick = this.m_UI.FindAction("RightClick", true);
			this.m_UI_Navigate = this.m_UI.FindAction("Navigate", true);
			this.m_UI_Submit = this.m_UI.FindAction("Submit", true);
			this.m_UI_Cancel = this.m_UI.FindAction("Cancel", true);
			this.m_UI_TabPrevious = this.m_UI.FindAction("TabPrevious", true);
			this.m_UI_TabNext = this.m_UI.FindAction("TabNext", true);
			this.m_UI_DebugHealAndBreakFree = this.m_UI.FindAction("DebugHealAndBreakFree", true);
			this.m_UI_AnyButton = this.m_UI.FindAction("AnyButton", true);
		}

		// Token: 0x06000A0F RID: 2575 RVA: 0x0002A4A3 File Offset: 0x000286A3
		public void Dispose()
		{
			Object.Destroy(this.asset);
		}

		// Token: 0x1700017F RID: 383
		// (get) Token: 0x06000A10 RID: 2576 RVA: 0x0002A4B0 File Offset: 0x000286B0
		// (set) Token: 0x06000A11 RID: 2577 RVA: 0x0002A4BD File Offset: 0x000286BD
		public InputBinding? bindingMask
		{
			get
			{
				return this.asset.bindingMask;
			}
			set
			{
				this.asset.bindingMask = value;
			}
		}

		// Token: 0x17000180 RID: 384
		// (get) Token: 0x06000A12 RID: 2578 RVA: 0x0002A4CB File Offset: 0x000286CB
		// (set) Token: 0x06000A13 RID: 2579 RVA: 0x0002A4D8 File Offset: 0x000286D8
		public ReadOnlyArray<InputDevice>? devices
		{
			get
			{
				return this.asset.devices;
			}
			set
			{
				this.asset.devices = value;
			}
		}

		// Token: 0x17000181 RID: 385
		// (get) Token: 0x06000A14 RID: 2580 RVA: 0x0002A4E6 File Offset: 0x000286E6
		public ReadOnlyArray<InputControlScheme> controlSchemes
		{
			get
			{
				return this.asset.controlSchemes;
			}
		}

		// Token: 0x06000A15 RID: 2581 RVA: 0x0002A4F3 File Offset: 0x000286F3
		public bool Contains(InputAction action)
		{
			return this.asset.Contains(action);
		}

		// Token: 0x06000A16 RID: 2582 RVA: 0x0002A501 File Offset: 0x00028701
		public IEnumerator<InputAction> GetEnumerator()
		{
			return this.asset.GetEnumerator();
		}

		// Token: 0x06000A17 RID: 2583 RVA: 0x0002A50E File Offset: 0x0002870E
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x06000A18 RID: 2584 RVA: 0x0002A516 File Offset: 0x00028716
		public void Enable()
		{
			this.asset.Enable();
		}

		// Token: 0x06000A19 RID: 2585 RVA: 0x0002A523 File Offset: 0x00028723
		public void Disable()
		{
			this.asset.Disable();
		}

		// Token: 0x17000182 RID: 386
		// (get) Token: 0x06000A1A RID: 2586 RVA: 0x0002A530 File Offset: 0x00028730
		public IEnumerable<InputBinding> bindings
		{
			get
			{
				return this.asset.bindings;
			}
		}

		// Token: 0x06000A1B RID: 2587 RVA: 0x0002A53D File Offset: 0x0002873D
		public InputAction FindAction(string actionNameOrId, bool throwIfNotFound = false)
		{
			return this.asset.FindAction(actionNameOrId, throwIfNotFound);
		}

		// Token: 0x06000A1C RID: 2588 RVA: 0x0002A54C File Offset: 0x0002874C
		public int FindBinding(InputBinding bindingMask, out InputAction action)
		{
			return this.asset.FindBinding(bindingMask, out action);
		}

		// Token: 0x17000183 RID: 387
		// (get) Token: 0x06000A1D RID: 2589 RVA: 0x0002A55B File Offset: 0x0002875B
		public PlayerInputActions.GameplayActions Gameplay
		{
			get
			{
				return new PlayerInputActions.GameplayActions(this);
			}
		}

		// Token: 0x17000184 RID: 388
		// (get) Token: 0x06000A1E RID: 2590 RVA: 0x0002A563 File Offset: 0x00028763
		public PlayerInputActions.UIActions UI
		{
			get
			{
				return new PlayerInputActions.UIActions(this);
			}
		}

		// Token: 0x17000185 RID: 389
		// (get) Token: 0x06000A1F RID: 2591 RVA: 0x0002A56C File Offset: 0x0002876C
		public InputControlScheme KeyboardMouseScheme
		{
			get
			{
				if (this.m_KeyboardMouseSchemeIndex == -1)
				{
					this.m_KeyboardMouseSchemeIndex = this.asset.FindControlSchemeIndex("Keyboard&Mouse");
				}
				return this.asset.controlSchemes[this.m_KeyboardMouseSchemeIndex];
			}
		}

		// Token: 0x17000186 RID: 390
		// (get) Token: 0x06000A20 RID: 2592 RVA: 0x0002A5B4 File Offset: 0x000287B4
		public InputControlScheme GamepadScheme
		{
			get
			{
				if (this.m_GamepadSchemeIndex == -1)
				{
					this.m_GamepadSchemeIndex = this.asset.FindControlSchemeIndex("Gamepad");
				}
				return this.asset.controlSchemes[this.m_GamepadSchemeIndex];
			}
		}

		// Token: 0x17000187 RID: 391
		// (get) Token: 0x06000A21 RID: 2593 RVA: 0x0002A5FC File Offset: 0x000287FC
		public InputControlScheme TouchScheme
		{
			get
			{
				if (this.m_TouchSchemeIndex == -1)
				{
					this.m_TouchSchemeIndex = this.asset.FindControlSchemeIndex("Touch");
				}
				return this.asset.controlSchemes[this.m_TouchSchemeIndex];
			}
		}

		// Token: 0x17000188 RID: 392
		// (get) Token: 0x06000A22 RID: 2594 RVA: 0x0002A644 File Offset: 0x00028844
		public InputControlScheme JoystickScheme
		{
			get
			{
				if (this.m_JoystickSchemeIndex == -1)
				{
					this.m_JoystickSchemeIndex = this.asset.FindControlSchemeIndex("Joystick");
				}
				return this.asset.controlSchemes[this.m_JoystickSchemeIndex];
			}
		}

		// Token: 0x17000189 RID: 393
		// (get) Token: 0x06000A23 RID: 2595 RVA: 0x0002A68C File Offset: 0x0002888C
		public InputControlScheme XRScheme
		{
			get
			{
				if (this.m_XRSchemeIndex == -1)
				{
					this.m_XRSchemeIndex = this.asset.FindControlSchemeIndex("XR");
				}
				return this.asset.controlSchemes[this.m_XRSchemeIndex];
			}
		}

		// Token: 0x040008B6 RID: 2230
		private readonly InputActionMap m_Gameplay;

		// Token: 0x040008B7 RID: 2231
		private PlayerInputActions.IGameplayActions m_GameplayActionsCallbackInterface;

		// Token: 0x040008B8 RID: 2232
		private readonly InputAction m_Gameplay_Movement;

		// Token: 0x040008B9 RID: 2233
		private readonly InputAction m_Gameplay_AimPosition;

		// Token: 0x040008BA RID: 2234
		private readonly InputAction m_Gameplay_AimDirection;

		// Token: 0x040008BB RID: 2235
		private readonly InputAction m_Gameplay_Fire;

		// Token: 0x040008BC RID: 2236
		private readonly InputAction m_Gameplay_Reload;

		// Token: 0x040008BD RID: 2237
		private readonly InputAction m_Gameplay_Sprint;

		// Token: 0x040008BE RID: 2238
		private readonly InputAction m_Gameplay_Interact;

		// Token: 0x040008BF RID: 2239
		private readonly InputAction m_Gameplay_Surrender;

		// Token: 0x040008C0 RID: 2240
		private readonly InputAction m_Gameplay_Jump;

		// Token: 0x040008C1 RID: 2241
		private readonly InputAction m_Gameplay_SwitchWeapons;

		// Token: 0x040008C2 RID: 2242
		private readonly InputAction m_Gameplay_ToggleZoom;

		// Token: 0x040008C3 RID: 2243
		private readonly InputAction m_Gameplay_DebugAddGems;

		// Token: 0x040008C4 RID: 2244
		private readonly InputAction m_Gameplay_SkipWaveWait;

		// Token: 0x040008C5 RID: 2245
		private readonly InputAction m_Gameplay_SelectWeaponType1;

		// Token: 0x040008C6 RID: 2246
		private readonly InputAction m_Gameplay_SelectWeaponType2;

		// Token: 0x040008C7 RID: 2247
		private readonly InputAction m_Gameplay_SelectWeaponType3;

		// Token: 0x040008C8 RID: 2248
		private readonly InputAction m_Gameplay_SelectWeaponType4;

		// Token: 0x040008C9 RID: 2249
		private readonly InputAction m_Gameplay_SelectWeaponType5;

		// Token: 0x040008CA RID: 2250
		private readonly InputAction m_Gameplay_SelectWeaponType6;

		// Token: 0x040008CB RID: 2251
		private readonly InputAction m_Gameplay_SelectWeaponType7;

		// Token: 0x040008CC RID: 2252
		private readonly InputAction m_Gameplay_SelectWeaponType8;

		// Token: 0x040008CD RID: 2253
		private readonly InputAction m_Gameplay_SelectWeaponType9;

		// Token: 0x040008CE RID: 2254
		private readonly InputAction m_Gameplay_IncrementWeaponType;

		// Token: 0x040008CF RID: 2255
		private readonly InputAction m_Gameplay_DecrementWeaponType;

		// Token: 0x040008D0 RID: 2256
		private readonly InputAction m_Gameplay_IncrementWeaponSlotIndex;

		// Token: 0x040008D1 RID: 2257
		private readonly InputAction m_Gameplay_DecrementWeaponSlotIndex;

		// Token: 0x040008D2 RID: 2258
		private readonly InputAction m_Gameplay_ToggleFlashlight;

		// Token: 0x040008D3 RID: 2259
		private readonly InputAction m_Gameplay_IncrementWeapon;

		// Token: 0x040008D4 RID: 2260
		private readonly InputAction m_Gameplay_DecrementWeapon;

		// Token: 0x040008D5 RID: 2261
		private readonly InputActionMap m_UI;

		// Token: 0x040008D6 RID: 2262
		private PlayerInputActions.IUIActions m_UIActionsCallbackInterface;

		// Token: 0x040008D7 RID: 2263
		private readonly InputAction m_UI_Pause;

		// Token: 0x040008D8 RID: 2264
		private readonly InputAction m_UI_Point;

		// Token: 0x040008D9 RID: 2265
		private readonly InputAction m_UI_Click;

		// Token: 0x040008DA RID: 2266
		private readonly InputAction m_UI_ScrollWheel;

		// Token: 0x040008DB RID: 2267
		private readonly InputAction m_UI_RightClick;

		// Token: 0x040008DC RID: 2268
		private readonly InputAction m_UI_Navigate;

		// Token: 0x040008DD RID: 2269
		private readonly InputAction m_UI_Submit;

		// Token: 0x040008DE RID: 2270
		private readonly InputAction m_UI_Cancel;

		// Token: 0x040008DF RID: 2271
		private readonly InputAction m_UI_TabPrevious;

		// Token: 0x040008E0 RID: 2272
		private readonly InputAction m_UI_TabNext;

		// Token: 0x040008E1 RID: 2273
		private readonly InputAction m_UI_DebugHealAndBreakFree;

		// Token: 0x040008E2 RID: 2274
		private readonly InputAction m_UI_AnyButton;

		// Token: 0x040008E3 RID: 2275
		private int m_KeyboardMouseSchemeIndex = -1;

		// Token: 0x040008E4 RID: 2276
		private int m_GamepadSchemeIndex = -1;

		// Token: 0x040008E5 RID: 2277
		private int m_TouchSchemeIndex = -1;

		// Token: 0x040008E6 RID: 2278
		private int m_JoystickSchemeIndex = -1;

		// Token: 0x040008E7 RID: 2279
		private int m_XRSchemeIndex = -1;

		// Token: 0x02000288 RID: 648
		public struct GameplayActions
		{
			// Token: 0x06000DE4 RID: 3556 RVA: 0x000329FD File Offset: 0x00030BFD
			public GameplayActions(PlayerInputActions wrapper)
			{
				this.m_Wrapper = wrapper;
			}

			// Token: 0x1700020B RID: 523
			// (get) Token: 0x06000DE5 RID: 3557 RVA: 0x00032A06 File Offset: 0x00030C06
			public InputAction Movement
			{
				get
				{
					return this.m_Wrapper.m_Gameplay_Movement;
				}
			}

			// Token: 0x1700020C RID: 524
			// (get) Token: 0x06000DE6 RID: 3558 RVA: 0x00032A13 File Offset: 0x00030C13
			public InputAction AimPosition
			{
				get
				{
					return this.m_Wrapper.m_Gameplay_AimPosition;
				}
			}

			// Token: 0x1700020D RID: 525
			// (get) Token: 0x06000DE7 RID: 3559 RVA: 0x00032A20 File Offset: 0x00030C20
			public InputAction AimDirection
			{
				get
				{
					return this.m_Wrapper.m_Gameplay_AimDirection;
				}
			}

			// Token: 0x1700020E RID: 526
			// (get) Token: 0x06000DE8 RID: 3560 RVA: 0x00032A2D File Offset: 0x00030C2D
			public InputAction Fire
			{
				get
				{
					return this.m_Wrapper.m_Gameplay_Fire;
				}
			}

			// Token: 0x1700020F RID: 527
			// (get) Token: 0x06000DE9 RID: 3561 RVA: 0x00032A3A File Offset: 0x00030C3A
			public InputAction Reload
			{
				get
				{
					return this.m_Wrapper.m_Gameplay_Reload;
				}
			}

			// Token: 0x17000210 RID: 528
			// (get) Token: 0x06000DEA RID: 3562 RVA: 0x00032A47 File Offset: 0x00030C47
			public InputAction Sprint
			{
				get
				{
					return this.m_Wrapper.m_Gameplay_Sprint;
				}
			}

			// Token: 0x17000211 RID: 529
			// (get) Token: 0x06000DEB RID: 3563 RVA: 0x00032A54 File Offset: 0x00030C54
			public InputAction Interact
			{
				get
				{
					return this.m_Wrapper.m_Gameplay_Interact;
				}
			}

			// Token: 0x17000212 RID: 530
			// (get) Token: 0x06000DEC RID: 3564 RVA: 0x00032A61 File Offset: 0x00030C61
			public InputAction Surrender
			{
				get
				{
					return this.m_Wrapper.m_Gameplay_Surrender;
				}
			}

			// Token: 0x17000213 RID: 531
			// (get) Token: 0x06000DED RID: 3565 RVA: 0x00032A6E File Offset: 0x00030C6E
			public InputAction Jump
			{
				get
				{
					return this.m_Wrapper.m_Gameplay_Jump;
				}
			}

			// Token: 0x17000214 RID: 532
			// (get) Token: 0x06000DEE RID: 3566 RVA: 0x00032A7B File Offset: 0x00030C7B
			public InputAction SwitchWeapons
			{
				get
				{
					return this.m_Wrapper.m_Gameplay_SwitchWeapons;
				}
			}

			// Token: 0x17000215 RID: 533
			// (get) Token: 0x06000DEF RID: 3567 RVA: 0x00032A88 File Offset: 0x00030C88
			public InputAction ToggleZoom
			{
				get
				{
					return this.m_Wrapper.m_Gameplay_ToggleZoom;
				}
			}

			// Token: 0x17000216 RID: 534
			// (get) Token: 0x06000DF0 RID: 3568 RVA: 0x00032A95 File Offset: 0x00030C95
			public InputAction DebugAddGems
			{
				get
				{
					return this.m_Wrapper.m_Gameplay_DebugAddGems;
				}
			}

			// Token: 0x17000217 RID: 535
			// (get) Token: 0x06000DF1 RID: 3569 RVA: 0x00032AA2 File Offset: 0x00030CA2
			public InputAction SkipWaveWait
			{
				get
				{
					return this.m_Wrapper.m_Gameplay_SkipWaveWait;
				}
			}

			// Token: 0x17000218 RID: 536
			// (get) Token: 0x06000DF2 RID: 3570 RVA: 0x00032AAF File Offset: 0x00030CAF
			public InputAction SelectWeaponType1
			{
				get
				{
					return this.m_Wrapper.m_Gameplay_SelectWeaponType1;
				}
			}

			// Token: 0x17000219 RID: 537
			// (get) Token: 0x06000DF3 RID: 3571 RVA: 0x00032ABC File Offset: 0x00030CBC
			public InputAction SelectWeaponType2
			{
				get
				{
					return this.m_Wrapper.m_Gameplay_SelectWeaponType2;
				}
			}

			// Token: 0x1700021A RID: 538
			// (get) Token: 0x06000DF4 RID: 3572 RVA: 0x00032AC9 File Offset: 0x00030CC9
			public InputAction SelectWeaponType3
			{
				get
				{
					return this.m_Wrapper.m_Gameplay_SelectWeaponType3;
				}
			}

			// Token: 0x1700021B RID: 539
			// (get) Token: 0x06000DF5 RID: 3573 RVA: 0x00032AD6 File Offset: 0x00030CD6
			public InputAction SelectWeaponType4
			{
				get
				{
					return this.m_Wrapper.m_Gameplay_SelectWeaponType4;
				}
			}

			// Token: 0x1700021C RID: 540
			// (get) Token: 0x06000DF6 RID: 3574 RVA: 0x00032AE3 File Offset: 0x00030CE3
			public InputAction SelectWeaponType5
			{
				get
				{
					return this.m_Wrapper.m_Gameplay_SelectWeaponType5;
				}
			}

			// Token: 0x1700021D RID: 541
			// (get) Token: 0x06000DF7 RID: 3575 RVA: 0x00032AF0 File Offset: 0x00030CF0
			public InputAction SelectWeaponType6
			{
				get
				{
					return this.m_Wrapper.m_Gameplay_SelectWeaponType6;
				}
			}

			// Token: 0x1700021E RID: 542
			// (get) Token: 0x06000DF8 RID: 3576 RVA: 0x00032AFD File Offset: 0x00030CFD
			public InputAction SelectWeaponType7
			{
				get
				{
					return this.m_Wrapper.m_Gameplay_SelectWeaponType7;
				}
			}

			// Token: 0x1700021F RID: 543
			// (get) Token: 0x06000DF9 RID: 3577 RVA: 0x00032B0A File Offset: 0x00030D0A
			public InputAction SelectWeaponType8
			{
				get
				{
					return this.m_Wrapper.m_Gameplay_SelectWeaponType8;
				}
			}

			// Token: 0x17000220 RID: 544
			// (get) Token: 0x06000DFA RID: 3578 RVA: 0x00032B17 File Offset: 0x00030D17
			public InputAction SelectWeaponType9
			{
				get
				{
					return this.m_Wrapper.m_Gameplay_SelectWeaponType9;
				}
			}

			// Token: 0x17000221 RID: 545
			// (get) Token: 0x06000DFB RID: 3579 RVA: 0x00032B24 File Offset: 0x00030D24
			public InputAction IncrementWeaponType
			{
				get
				{
					return this.m_Wrapper.m_Gameplay_IncrementWeaponType;
				}
			}

			// Token: 0x17000222 RID: 546
			// (get) Token: 0x06000DFC RID: 3580 RVA: 0x00032B31 File Offset: 0x00030D31
			public InputAction DecrementWeaponType
			{
				get
				{
					return this.m_Wrapper.m_Gameplay_DecrementWeaponType;
				}
			}

			// Token: 0x17000223 RID: 547
			// (get) Token: 0x06000DFD RID: 3581 RVA: 0x00032B3E File Offset: 0x00030D3E
			public InputAction IncrementWeaponSlotIndex
			{
				get
				{
					return this.m_Wrapper.m_Gameplay_IncrementWeaponSlotIndex;
				}
			}

			// Token: 0x17000224 RID: 548
			// (get) Token: 0x06000DFE RID: 3582 RVA: 0x00032B4B File Offset: 0x00030D4B
			public InputAction DecrementWeaponSlotIndex
			{
				get
				{
					return this.m_Wrapper.m_Gameplay_DecrementWeaponSlotIndex;
				}
			}

			// Token: 0x17000225 RID: 549
			// (get) Token: 0x06000DFF RID: 3583 RVA: 0x00032B58 File Offset: 0x00030D58
			public InputAction ToggleFlashlight
			{
				get
				{
					return this.m_Wrapper.m_Gameplay_ToggleFlashlight;
				}
			}

			// Token: 0x17000226 RID: 550
			// (get) Token: 0x06000E00 RID: 3584 RVA: 0x00032B65 File Offset: 0x00030D65
			public InputAction IncrementWeapon
			{
				get
				{
					return this.m_Wrapper.m_Gameplay_IncrementWeapon;
				}
			}

			// Token: 0x17000227 RID: 551
			// (get) Token: 0x06000E01 RID: 3585 RVA: 0x00032B72 File Offset: 0x00030D72
			public InputAction DecrementWeapon
			{
				get
				{
					return this.m_Wrapper.m_Gameplay_DecrementWeapon;
				}
			}

			// Token: 0x06000E02 RID: 3586 RVA: 0x00032B7F File Offset: 0x00030D7F
			public InputActionMap Get()
			{
				return this.m_Wrapper.m_Gameplay;
			}

			// Token: 0x06000E03 RID: 3587 RVA: 0x00032B8C File Offset: 0x00030D8C
			public void Enable()
			{
				this.Get().Enable();
			}

			// Token: 0x06000E04 RID: 3588 RVA: 0x00032B99 File Offset: 0x00030D99
			public void Disable()
			{
				this.Get().Disable();
			}

			// Token: 0x17000228 RID: 552
			// (get) Token: 0x06000E05 RID: 3589 RVA: 0x00032BA6 File Offset: 0x00030DA6
			public bool enabled
			{
				get
				{
					return this.Get().enabled;
				}
			}

			// Token: 0x06000E06 RID: 3590 RVA: 0x00032BB3 File Offset: 0x00030DB3
			public static implicit operator InputActionMap(PlayerInputActions.GameplayActions set)
			{
				return set.Get();
			}

			// Token: 0x06000E07 RID: 3591 RVA: 0x00032BBC File Offset: 0x00030DBC
			public void SetCallbacks(PlayerInputActions.IGameplayActions instance)
			{
				if (this.m_Wrapper.m_GameplayActionsCallbackInterface != null)
				{
					this.Movement.started -= this.m_Wrapper.m_GameplayActionsCallbackInterface.OnMovement;
					this.Movement.performed -= this.m_Wrapper.m_GameplayActionsCallbackInterface.OnMovement;
					this.Movement.canceled -= this.m_Wrapper.m_GameplayActionsCallbackInterface.OnMovement;
					this.AimPosition.started -= this.m_Wrapper.m_GameplayActionsCallbackInterface.OnAimPosition;
					this.AimPosition.performed -= this.m_Wrapper.m_GameplayActionsCallbackInterface.OnAimPosition;
					this.AimPosition.canceled -= this.m_Wrapper.m_GameplayActionsCallbackInterface.OnAimPosition;
					this.AimDirection.started -= this.m_Wrapper.m_GameplayActionsCallbackInterface.OnAimDirection;
					this.AimDirection.performed -= this.m_Wrapper.m_GameplayActionsCallbackInterface.OnAimDirection;
					this.AimDirection.canceled -= this.m_Wrapper.m_GameplayActionsCallbackInterface.OnAimDirection;
					this.Fire.started -= this.m_Wrapper.m_GameplayActionsCallbackInterface.OnFire;
					this.Fire.performed -= this.m_Wrapper.m_GameplayActionsCallbackInterface.OnFire;
					this.Fire.canceled -= this.m_Wrapper.m_GameplayActionsCallbackInterface.OnFire;
					this.Reload.started -= this.m_Wrapper.m_GameplayActionsCallbackInterface.OnReload;
					this.Reload.performed -= this.m_Wrapper.m_GameplayActionsCallbackInterface.OnReload;
					this.Reload.canceled -= this.m_Wrapper.m_GameplayActionsCallbackInterface.OnReload;
					this.Sprint.started -= this.m_Wrapper.m_GameplayActionsCallbackInterface.OnSprint;
					this.Sprint.performed -= this.m_Wrapper.m_GameplayActionsCallbackInterface.OnSprint;
					this.Sprint.canceled -= this.m_Wrapper.m_GameplayActionsCallbackInterface.OnSprint;
					this.Interact.started -= this.m_Wrapper.m_GameplayActionsCallbackInterface.OnInteract;
					this.Interact.performed -= this.m_Wrapper.m_GameplayActionsCallbackInterface.OnInteract;
					this.Interact.canceled -= this.m_Wrapper.m_GameplayActionsCallbackInterface.OnInteract;
					this.Surrender.started -= this.m_Wrapper.m_GameplayActionsCallbackInterface.OnSurrender;
					this.Surrender.performed -= this.m_Wrapper.m_GameplayActionsCallbackInterface.OnSurrender;
					this.Surrender.canceled -= this.m_Wrapper.m_GameplayActionsCallbackInterface.OnSurrender;
					this.Jump.started -= this.m_Wrapper.m_GameplayActionsCallbackInterface.OnJump;
					this.Jump.performed -= this.m_Wrapper.m_GameplayActionsCallbackInterface.OnJump;
					this.Jump.canceled -= this.m_Wrapper.m_GameplayActionsCallbackInterface.OnJump;
					this.SwitchWeapons.started -= this.m_Wrapper.m_GameplayActionsCallbackInterface.OnSwitchWeapons;
					this.SwitchWeapons.performed -= this.m_Wrapper.m_GameplayActionsCallbackInterface.OnSwitchWeapons;
					this.SwitchWeapons.canceled -= this.m_Wrapper.m_GameplayActionsCallbackInterface.OnSwitchWeapons;
					this.ToggleZoom.started -= this.m_Wrapper.m_GameplayActionsCallbackInterface.OnToggleZoom;
					this.ToggleZoom.performed -= this.m_Wrapper.m_GameplayActionsCallbackInterface.OnToggleZoom;
					this.ToggleZoom.canceled -= this.m_Wrapper.m_GameplayActionsCallbackInterface.OnToggleZoom;
					this.DebugAddGems.started -= this.m_Wrapper.m_GameplayActionsCallbackInterface.OnDebugAddGems;
					this.DebugAddGems.performed -= this.m_Wrapper.m_GameplayActionsCallbackInterface.OnDebugAddGems;
					this.DebugAddGems.canceled -= this.m_Wrapper.m_GameplayActionsCallbackInterface.OnDebugAddGems;
					this.SkipWaveWait.started -= this.m_Wrapper.m_GameplayActionsCallbackInterface.OnSkipWaveWait;
					this.SkipWaveWait.performed -= this.m_Wrapper.m_GameplayActionsCallbackInterface.OnSkipWaveWait;
					this.SkipWaveWait.canceled -= this.m_Wrapper.m_GameplayActionsCallbackInterface.OnSkipWaveWait;
					this.SelectWeaponType1.started -= this.m_Wrapper.m_GameplayActionsCallbackInterface.OnSelectWeaponType1;
					this.SelectWeaponType1.performed -= this.m_Wrapper.m_GameplayActionsCallbackInterface.OnSelectWeaponType1;
					this.SelectWeaponType1.canceled -= this.m_Wrapper.m_GameplayActionsCallbackInterface.OnSelectWeaponType1;
					this.SelectWeaponType2.started -= this.m_Wrapper.m_GameplayActionsCallbackInterface.OnSelectWeaponType2;
					this.SelectWeaponType2.performed -= this.m_Wrapper.m_GameplayActionsCallbackInterface.OnSelectWeaponType2;
					this.SelectWeaponType2.canceled -= this.m_Wrapper.m_GameplayActionsCallbackInterface.OnSelectWeaponType2;
					this.SelectWeaponType3.started -= this.m_Wrapper.m_GameplayActionsCallbackInterface.OnSelectWeaponType3;
					this.SelectWeaponType3.performed -= this.m_Wrapper.m_GameplayActionsCallbackInterface.OnSelectWeaponType3;
					this.SelectWeaponType3.canceled -= this.m_Wrapper.m_GameplayActionsCallbackInterface.OnSelectWeaponType3;
					this.SelectWeaponType4.started -= this.m_Wrapper.m_GameplayActionsCallbackInterface.OnSelectWeaponType4;
					this.SelectWeaponType4.performed -= this.m_Wrapper.m_GameplayActionsCallbackInterface.OnSelectWeaponType4;
					this.SelectWeaponType4.canceled -= this.m_Wrapper.m_GameplayActionsCallbackInterface.OnSelectWeaponType4;
					this.SelectWeaponType5.started -= this.m_Wrapper.m_GameplayActionsCallbackInterface.OnSelectWeaponType5;
					this.SelectWeaponType5.performed -= this.m_Wrapper.m_GameplayActionsCallbackInterface.OnSelectWeaponType5;
					this.SelectWeaponType5.canceled -= this.m_Wrapper.m_GameplayActionsCallbackInterface.OnSelectWeaponType5;
					this.SelectWeaponType6.started -= this.m_Wrapper.m_GameplayActionsCallbackInterface.OnSelectWeaponType6;
					this.SelectWeaponType6.performed -= this.m_Wrapper.m_GameplayActionsCallbackInterface.OnSelectWeaponType6;
					this.SelectWeaponType6.canceled -= this.m_Wrapper.m_GameplayActionsCallbackInterface.OnSelectWeaponType6;
					this.SelectWeaponType7.started -= this.m_Wrapper.m_GameplayActionsCallbackInterface.OnSelectWeaponType7;
					this.SelectWeaponType7.performed -= this.m_Wrapper.m_GameplayActionsCallbackInterface.OnSelectWeaponType7;
					this.SelectWeaponType7.canceled -= this.m_Wrapper.m_GameplayActionsCallbackInterface.OnSelectWeaponType7;
					this.SelectWeaponType8.started -= this.m_Wrapper.m_GameplayActionsCallbackInterface.OnSelectWeaponType8;
					this.SelectWeaponType8.performed -= this.m_Wrapper.m_GameplayActionsCallbackInterface.OnSelectWeaponType8;
					this.SelectWeaponType8.canceled -= this.m_Wrapper.m_GameplayActionsCallbackInterface.OnSelectWeaponType8;
					this.SelectWeaponType9.started -= this.m_Wrapper.m_GameplayActionsCallbackInterface.OnSelectWeaponType9;
					this.SelectWeaponType9.performed -= this.m_Wrapper.m_GameplayActionsCallbackInterface.OnSelectWeaponType9;
					this.SelectWeaponType9.canceled -= this.m_Wrapper.m_GameplayActionsCallbackInterface.OnSelectWeaponType9;
					this.IncrementWeaponType.started -= this.m_Wrapper.m_GameplayActionsCallbackInterface.OnIncrementWeaponType;
					this.IncrementWeaponType.performed -= this.m_Wrapper.m_GameplayActionsCallbackInterface.OnIncrementWeaponType;
					this.IncrementWeaponType.canceled -= this.m_Wrapper.m_GameplayActionsCallbackInterface.OnIncrementWeaponType;
					this.DecrementWeaponType.started -= this.m_Wrapper.m_GameplayActionsCallbackInterface.OnDecrementWeaponType;
					this.DecrementWeaponType.performed -= this.m_Wrapper.m_GameplayActionsCallbackInterface.OnDecrementWeaponType;
					this.DecrementWeaponType.canceled -= this.m_Wrapper.m_GameplayActionsCallbackInterface.OnDecrementWeaponType;
					this.IncrementWeaponSlotIndex.started -= this.m_Wrapper.m_GameplayActionsCallbackInterface.OnIncrementWeaponSlotIndex;
					this.IncrementWeaponSlotIndex.performed -= this.m_Wrapper.m_GameplayActionsCallbackInterface.OnIncrementWeaponSlotIndex;
					this.IncrementWeaponSlotIndex.canceled -= this.m_Wrapper.m_GameplayActionsCallbackInterface.OnIncrementWeaponSlotIndex;
					this.DecrementWeaponSlotIndex.started -= this.m_Wrapper.m_GameplayActionsCallbackInterface.OnDecrementWeaponSlotIndex;
					this.DecrementWeaponSlotIndex.performed -= this.m_Wrapper.m_GameplayActionsCallbackInterface.OnDecrementWeaponSlotIndex;
					this.DecrementWeaponSlotIndex.canceled -= this.m_Wrapper.m_GameplayActionsCallbackInterface.OnDecrementWeaponSlotIndex;
					this.ToggleFlashlight.started -= this.m_Wrapper.m_GameplayActionsCallbackInterface.OnToggleFlashlight;
					this.ToggleFlashlight.performed -= this.m_Wrapper.m_GameplayActionsCallbackInterface.OnToggleFlashlight;
					this.ToggleFlashlight.canceled -= this.m_Wrapper.m_GameplayActionsCallbackInterface.OnToggleFlashlight;
					this.IncrementWeapon.started -= this.m_Wrapper.m_GameplayActionsCallbackInterface.OnIncrementWeapon;
					this.IncrementWeapon.performed -= this.m_Wrapper.m_GameplayActionsCallbackInterface.OnIncrementWeapon;
					this.IncrementWeapon.canceled -= this.m_Wrapper.m_GameplayActionsCallbackInterface.OnIncrementWeapon;
					this.DecrementWeapon.started -= this.m_Wrapper.m_GameplayActionsCallbackInterface.OnDecrementWeapon;
					this.DecrementWeapon.performed -= this.m_Wrapper.m_GameplayActionsCallbackInterface.OnDecrementWeapon;
					this.DecrementWeapon.canceled -= this.m_Wrapper.m_GameplayActionsCallbackInterface.OnDecrementWeapon;
				}
				this.m_Wrapper.m_GameplayActionsCallbackInterface = instance;
				if (instance != null)
				{
					this.Movement.started += instance.OnMovement;
					this.Movement.performed += instance.OnMovement;
					this.Movement.canceled += instance.OnMovement;
					this.AimPosition.started += instance.OnAimPosition;
					this.AimPosition.performed += instance.OnAimPosition;
					this.AimPosition.canceled += instance.OnAimPosition;
					this.AimDirection.started += instance.OnAimDirection;
					this.AimDirection.performed += instance.OnAimDirection;
					this.AimDirection.canceled += instance.OnAimDirection;
					this.Fire.started += instance.OnFire;
					this.Fire.performed += instance.OnFire;
					this.Fire.canceled += instance.OnFire;
					this.Reload.started += instance.OnReload;
					this.Reload.performed += instance.OnReload;
					this.Reload.canceled += instance.OnReload;
					this.Sprint.started += instance.OnSprint;
					this.Sprint.performed += instance.OnSprint;
					this.Sprint.canceled += instance.OnSprint;
					this.Interact.started += instance.OnInteract;
					this.Interact.performed += instance.OnInteract;
					this.Interact.canceled += instance.OnInteract;
					this.Surrender.started += instance.OnSurrender;
					this.Surrender.performed += instance.OnSurrender;
					this.Surrender.canceled += instance.OnSurrender;
					this.Jump.started += instance.OnJump;
					this.Jump.performed += instance.OnJump;
					this.Jump.canceled += instance.OnJump;
					this.SwitchWeapons.started += instance.OnSwitchWeapons;
					this.SwitchWeapons.performed += instance.OnSwitchWeapons;
					this.SwitchWeapons.canceled += instance.OnSwitchWeapons;
					this.ToggleZoom.started += instance.OnToggleZoom;
					this.ToggleZoom.performed += instance.OnToggleZoom;
					this.ToggleZoom.canceled += instance.OnToggleZoom;
					this.DebugAddGems.started += instance.OnDebugAddGems;
					this.DebugAddGems.performed += instance.OnDebugAddGems;
					this.DebugAddGems.canceled += instance.OnDebugAddGems;
					this.SkipWaveWait.started += instance.OnSkipWaveWait;
					this.SkipWaveWait.performed += instance.OnSkipWaveWait;
					this.SkipWaveWait.canceled += instance.OnSkipWaveWait;
					this.SelectWeaponType1.started += instance.OnSelectWeaponType1;
					this.SelectWeaponType1.performed += instance.OnSelectWeaponType1;
					this.SelectWeaponType1.canceled += instance.OnSelectWeaponType1;
					this.SelectWeaponType2.started += instance.OnSelectWeaponType2;
					this.SelectWeaponType2.performed += instance.OnSelectWeaponType2;
					this.SelectWeaponType2.canceled += instance.OnSelectWeaponType2;
					this.SelectWeaponType3.started += instance.OnSelectWeaponType3;
					this.SelectWeaponType3.performed += instance.OnSelectWeaponType3;
					this.SelectWeaponType3.canceled += instance.OnSelectWeaponType3;
					this.SelectWeaponType4.started += instance.OnSelectWeaponType4;
					this.SelectWeaponType4.performed += instance.OnSelectWeaponType4;
					this.SelectWeaponType4.canceled += instance.OnSelectWeaponType4;
					this.SelectWeaponType5.started += instance.OnSelectWeaponType5;
					this.SelectWeaponType5.performed += instance.OnSelectWeaponType5;
					this.SelectWeaponType5.canceled += instance.OnSelectWeaponType5;
					this.SelectWeaponType6.started += instance.OnSelectWeaponType6;
					this.SelectWeaponType6.performed += instance.OnSelectWeaponType6;
					this.SelectWeaponType6.canceled += instance.OnSelectWeaponType6;
					this.SelectWeaponType7.started += instance.OnSelectWeaponType7;
					this.SelectWeaponType7.performed += instance.OnSelectWeaponType7;
					this.SelectWeaponType7.canceled += instance.OnSelectWeaponType7;
					this.SelectWeaponType8.started += instance.OnSelectWeaponType8;
					this.SelectWeaponType8.performed += instance.OnSelectWeaponType8;
					this.SelectWeaponType8.canceled += instance.OnSelectWeaponType8;
					this.SelectWeaponType9.started += instance.OnSelectWeaponType9;
					this.SelectWeaponType9.performed += instance.OnSelectWeaponType9;
					this.SelectWeaponType9.canceled += instance.OnSelectWeaponType9;
					this.IncrementWeaponType.started += instance.OnIncrementWeaponType;
					this.IncrementWeaponType.performed += instance.OnIncrementWeaponType;
					this.IncrementWeaponType.canceled += instance.OnIncrementWeaponType;
					this.DecrementWeaponType.started += instance.OnDecrementWeaponType;
					this.DecrementWeaponType.performed += instance.OnDecrementWeaponType;
					this.DecrementWeaponType.canceled += instance.OnDecrementWeaponType;
					this.IncrementWeaponSlotIndex.started += instance.OnIncrementWeaponSlotIndex;
					this.IncrementWeaponSlotIndex.performed += instance.OnIncrementWeaponSlotIndex;
					this.IncrementWeaponSlotIndex.canceled += instance.OnIncrementWeaponSlotIndex;
					this.DecrementWeaponSlotIndex.started += instance.OnDecrementWeaponSlotIndex;
					this.DecrementWeaponSlotIndex.performed += instance.OnDecrementWeaponSlotIndex;
					this.DecrementWeaponSlotIndex.canceled += instance.OnDecrementWeaponSlotIndex;
					this.ToggleFlashlight.started += instance.OnToggleFlashlight;
					this.ToggleFlashlight.performed += instance.OnToggleFlashlight;
					this.ToggleFlashlight.canceled += instance.OnToggleFlashlight;
					this.IncrementWeapon.started += instance.OnIncrementWeapon;
					this.IncrementWeapon.performed += instance.OnIncrementWeapon;
					this.IncrementWeapon.canceled += instance.OnIncrementWeapon;
					this.DecrementWeapon.started += instance.OnDecrementWeapon;
					this.DecrementWeapon.performed += instance.OnDecrementWeapon;
					this.DecrementWeapon.canceled += instance.OnDecrementWeapon;
				}
			}

			// Token: 0x04000BF5 RID: 3061
			private PlayerInputActions m_Wrapper;
		}

		// Token: 0x02000289 RID: 649
		public struct UIActions
		{
			// Token: 0x06000E08 RID: 3592 RVA: 0x00033FA1 File Offset: 0x000321A1
			public UIActions(PlayerInputActions wrapper)
			{
				this.m_Wrapper = wrapper;
			}

			// Token: 0x17000229 RID: 553
			// (get) Token: 0x06000E09 RID: 3593 RVA: 0x00033FAA File Offset: 0x000321AA
			public InputAction Pause
			{
				get
				{
					return this.m_Wrapper.m_UI_Pause;
				}
			}

			// Token: 0x1700022A RID: 554
			// (get) Token: 0x06000E0A RID: 3594 RVA: 0x00033FB7 File Offset: 0x000321B7
			public InputAction Point
			{
				get
				{
					return this.m_Wrapper.m_UI_Point;
				}
			}

			// Token: 0x1700022B RID: 555
			// (get) Token: 0x06000E0B RID: 3595 RVA: 0x00033FC4 File Offset: 0x000321C4
			public InputAction Click
			{
				get
				{
					return this.m_Wrapper.m_UI_Click;
				}
			}

			// Token: 0x1700022C RID: 556
			// (get) Token: 0x06000E0C RID: 3596 RVA: 0x00033FD1 File Offset: 0x000321D1
			public InputAction ScrollWheel
			{
				get
				{
					return this.m_Wrapper.m_UI_ScrollWheel;
				}
			}

			// Token: 0x1700022D RID: 557
			// (get) Token: 0x06000E0D RID: 3597 RVA: 0x00033FDE File Offset: 0x000321DE
			public InputAction RightClick
			{
				get
				{
					return this.m_Wrapper.m_UI_RightClick;
				}
			}

			// Token: 0x1700022E RID: 558
			// (get) Token: 0x06000E0E RID: 3598 RVA: 0x00033FEB File Offset: 0x000321EB
			public InputAction Navigate
			{
				get
				{
					return this.m_Wrapper.m_UI_Navigate;
				}
			}

			// Token: 0x1700022F RID: 559
			// (get) Token: 0x06000E0F RID: 3599 RVA: 0x00033FF8 File Offset: 0x000321F8
			public InputAction Submit
			{
				get
				{
					return this.m_Wrapper.m_UI_Submit;
				}
			}

			// Token: 0x17000230 RID: 560
			// (get) Token: 0x06000E10 RID: 3600 RVA: 0x00034005 File Offset: 0x00032205
			public InputAction Cancel
			{
				get
				{
					return this.m_Wrapper.m_UI_Cancel;
				}
			}

			// Token: 0x17000231 RID: 561
			// (get) Token: 0x06000E11 RID: 3601 RVA: 0x00034012 File Offset: 0x00032212
			public InputAction TabPrevious
			{
				get
				{
					return this.m_Wrapper.m_UI_TabPrevious;
				}
			}

			// Token: 0x17000232 RID: 562
			// (get) Token: 0x06000E12 RID: 3602 RVA: 0x0003401F File Offset: 0x0003221F
			public InputAction TabNext
			{
				get
				{
					return this.m_Wrapper.m_UI_TabNext;
				}
			}

			// Token: 0x17000233 RID: 563
			// (get) Token: 0x06000E13 RID: 3603 RVA: 0x0003402C File Offset: 0x0003222C
			public InputAction DebugHealAndBreakFree
			{
				get
				{
					return this.m_Wrapper.m_UI_DebugHealAndBreakFree;
				}
			}

			// Token: 0x17000234 RID: 564
			// (get) Token: 0x06000E14 RID: 3604 RVA: 0x00034039 File Offset: 0x00032239
			public InputAction AnyButton
			{
				get
				{
					return this.m_Wrapper.m_UI_AnyButton;
				}
			}

			// Token: 0x06000E15 RID: 3605 RVA: 0x00034046 File Offset: 0x00032246
			public InputActionMap Get()
			{
				return this.m_Wrapper.m_UI;
			}

			// Token: 0x06000E16 RID: 3606 RVA: 0x00034053 File Offset: 0x00032253
			public void Enable()
			{
				this.Get().Enable();
			}

			// Token: 0x06000E17 RID: 3607 RVA: 0x00034060 File Offset: 0x00032260
			public void Disable()
			{
				this.Get().Disable();
			}

			// Token: 0x17000235 RID: 565
			// (get) Token: 0x06000E18 RID: 3608 RVA: 0x0003406D File Offset: 0x0003226D
			public bool enabled
			{
				get
				{
					return this.Get().enabled;
				}
			}

			// Token: 0x06000E19 RID: 3609 RVA: 0x0003407A File Offset: 0x0003227A
			public static implicit operator InputActionMap(PlayerInputActions.UIActions set)
			{
				return set.Get();
			}

			// Token: 0x06000E1A RID: 3610 RVA: 0x00034084 File Offset: 0x00032284
			public void SetCallbacks(PlayerInputActions.IUIActions instance)
			{
				if (this.m_Wrapper.m_UIActionsCallbackInterface != null)
				{
					this.Pause.started -= this.m_Wrapper.m_UIActionsCallbackInterface.OnPause;
					this.Pause.performed -= this.m_Wrapper.m_UIActionsCallbackInterface.OnPause;
					this.Pause.canceled -= this.m_Wrapper.m_UIActionsCallbackInterface.OnPause;
					this.Point.started -= this.m_Wrapper.m_UIActionsCallbackInterface.OnPoint;
					this.Point.performed -= this.m_Wrapper.m_UIActionsCallbackInterface.OnPoint;
					this.Point.canceled -= this.m_Wrapper.m_UIActionsCallbackInterface.OnPoint;
					this.Click.started -= this.m_Wrapper.m_UIActionsCallbackInterface.OnClick;
					this.Click.performed -= this.m_Wrapper.m_UIActionsCallbackInterface.OnClick;
					this.Click.canceled -= this.m_Wrapper.m_UIActionsCallbackInterface.OnClick;
					this.ScrollWheel.started -= this.m_Wrapper.m_UIActionsCallbackInterface.OnScrollWheel;
					this.ScrollWheel.performed -= this.m_Wrapper.m_UIActionsCallbackInterface.OnScrollWheel;
					this.ScrollWheel.canceled -= this.m_Wrapper.m_UIActionsCallbackInterface.OnScrollWheel;
					this.RightClick.started -= this.m_Wrapper.m_UIActionsCallbackInterface.OnRightClick;
					this.RightClick.performed -= this.m_Wrapper.m_UIActionsCallbackInterface.OnRightClick;
					this.RightClick.canceled -= this.m_Wrapper.m_UIActionsCallbackInterface.OnRightClick;
					this.Navigate.started -= this.m_Wrapper.m_UIActionsCallbackInterface.OnNavigate;
					this.Navigate.performed -= this.m_Wrapper.m_UIActionsCallbackInterface.OnNavigate;
					this.Navigate.canceled -= this.m_Wrapper.m_UIActionsCallbackInterface.OnNavigate;
					this.Submit.started -= this.m_Wrapper.m_UIActionsCallbackInterface.OnSubmit;
					this.Submit.performed -= this.m_Wrapper.m_UIActionsCallbackInterface.OnSubmit;
					this.Submit.canceled -= this.m_Wrapper.m_UIActionsCallbackInterface.OnSubmit;
					this.Cancel.started -= this.m_Wrapper.m_UIActionsCallbackInterface.OnCancel;
					this.Cancel.performed -= this.m_Wrapper.m_UIActionsCallbackInterface.OnCancel;
					this.Cancel.canceled -= this.m_Wrapper.m_UIActionsCallbackInterface.OnCancel;
					this.TabPrevious.started -= this.m_Wrapper.m_UIActionsCallbackInterface.OnTabPrevious;
					this.TabPrevious.performed -= this.m_Wrapper.m_UIActionsCallbackInterface.OnTabPrevious;
					this.TabPrevious.canceled -= this.m_Wrapper.m_UIActionsCallbackInterface.OnTabPrevious;
					this.TabNext.started -= this.m_Wrapper.m_UIActionsCallbackInterface.OnTabNext;
					this.TabNext.performed -= this.m_Wrapper.m_UIActionsCallbackInterface.OnTabNext;
					this.TabNext.canceled -= this.m_Wrapper.m_UIActionsCallbackInterface.OnTabNext;
					this.DebugHealAndBreakFree.started -= this.m_Wrapper.m_UIActionsCallbackInterface.OnDebugHealAndBreakFree;
					this.DebugHealAndBreakFree.performed -= this.m_Wrapper.m_UIActionsCallbackInterface.OnDebugHealAndBreakFree;
					this.DebugHealAndBreakFree.canceled -= this.m_Wrapper.m_UIActionsCallbackInterface.OnDebugHealAndBreakFree;
					this.AnyButton.started -= this.m_Wrapper.m_UIActionsCallbackInterface.OnAnyButton;
					this.AnyButton.performed -= this.m_Wrapper.m_UIActionsCallbackInterface.OnAnyButton;
					this.AnyButton.canceled -= this.m_Wrapper.m_UIActionsCallbackInterface.OnAnyButton;
				}
				this.m_Wrapper.m_UIActionsCallbackInterface = instance;
				if (instance != null)
				{
					this.Pause.started += instance.OnPause;
					this.Pause.performed += instance.OnPause;
					this.Pause.canceled += instance.OnPause;
					this.Point.started += instance.OnPoint;
					this.Point.performed += instance.OnPoint;
					this.Point.canceled += instance.OnPoint;
					this.Click.started += instance.OnClick;
					this.Click.performed += instance.OnClick;
					this.Click.canceled += instance.OnClick;
					this.ScrollWheel.started += instance.OnScrollWheel;
					this.ScrollWheel.performed += instance.OnScrollWheel;
					this.ScrollWheel.canceled += instance.OnScrollWheel;
					this.RightClick.started += instance.OnRightClick;
					this.RightClick.performed += instance.OnRightClick;
					this.RightClick.canceled += instance.OnRightClick;
					this.Navigate.started += instance.OnNavigate;
					this.Navigate.performed += instance.OnNavigate;
					this.Navigate.canceled += instance.OnNavigate;
					this.Submit.started += instance.OnSubmit;
					this.Submit.performed += instance.OnSubmit;
					this.Submit.canceled += instance.OnSubmit;
					this.Cancel.started += instance.OnCancel;
					this.Cancel.performed += instance.OnCancel;
					this.Cancel.canceled += instance.OnCancel;
					this.TabPrevious.started += instance.OnTabPrevious;
					this.TabPrevious.performed += instance.OnTabPrevious;
					this.TabPrevious.canceled += instance.OnTabPrevious;
					this.TabNext.started += instance.OnTabNext;
					this.TabNext.performed += instance.OnTabNext;
					this.TabNext.canceled += instance.OnTabNext;
					this.DebugHealAndBreakFree.started += instance.OnDebugHealAndBreakFree;
					this.DebugHealAndBreakFree.performed += instance.OnDebugHealAndBreakFree;
					this.DebugHealAndBreakFree.canceled += instance.OnDebugHealAndBreakFree;
					this.AnyButton.started += instance.OnAnyButton;
					this.AnyButton.performed += instance.OnAnyButton;
					this.AnyButton.canceled += instance.OnAnyButton;
				}
			}

			// Token: 0x04000BF6 RID: 3062
			private PlayerInputActions m_Wrapper;
		}

		// Token: 0x0200028A RID: 650
		public interface IGameplayActions
		{
			// Token: 0x06000E1B RID: 3611
			void OnMovement(InputAction.CallbackContext context);

			// Token: 0x06000E1C RID: 3612
			void OnAimPosition(InputAction.CallbackContext context);

			// Token: 0x06000E1D RID: 3613
			void OnAimDirection(InputAction.CallbackContext context);

			// Token: 0x06000E1E RID: 3614
			void OnFire(InputAction.CallbackContext context);

			// Token: 0x06000E1F RID: 3615
			void OnReload(InputAction.CallbackContext context);

			// Token: 0x06000E20 RID: 3616
			void OnSprint(InputAction.CallbackContext context);

			// Token: 0x06000E21 RID: 3617
			void OnInteract(InputAction.CallbackContext context);

			// Token: 0x06000E22 RID: 3618
			void OnSurrender(InputAction.CallbackContext context);

			// Token: 0x06000E23 RID: 3619
			void OnJump(InputAction.CallbackContext context);

			// Token: 0x06000E24 RID: 3620
			void OnSwitchWeapons(InputAction.CallbackContext context);

			// Token: 0x06000E25 RID: 3621
			void OnToggleZoom(InputAction.CallbackContext context);

			// Token: 0x06000E26 RID: 3622
			void OnDebugAddGems(InputAction.CallbackContext context);

			// Token: 0x06000E27 RID: 3623
			void OnSkipWaveWait(InputAction.CallbackContext context);

			// Token: 0x06000E28 RID: 3624
			void OnSelectWeaponType1(InputAction.CallbackContext context);

			// Token: 0x06000E29 RID: 3625
			void OnSelectWeaponType2(InputAction.CallbackContext context);

			// Token: 0x06000E2A RID: 3626
			void OnSelectWeaponType3(InputAction.CallbackContext context);

			// Token: 0x06000E2B RID: 3627
			void OnSelectWeaponType4(InputAction.CallbackContext context);

			// Token: 0x06000E2C RID: 3628
			void OnSelectWeaponType5(InputAction.CallbackContext context);

			// Token: 0x06000E2D RID: 3629
			void OnSelectWeaponType6(InputAction.CallbackContext context);

			// Token: 0x06000E2E RID: 3630
			void OnSelectWeaponType7(InputAction.CallbackContext context);

			// Token: 0x06000E2F RID: 3631
			void OnSelectWeaponType8(InputAction.CallbackContext context);

			// Token: 0x06000E30 RID: 3632
			void OnSelectWeaponType9(InputAction.CallbackContext context);

			// Token: 0x06000E31 RID: 3633
			void OnIncrementWeaponType(InputAction.CallbackContext context);

			// Token: 0x06000E32 RID: 3634
			void OnDecrementWeaponType(InputAction.CallbackContext context);

			// Token: 0x06000E33 RID: 3635
			void OnIncrementWeaponSlotIndex(InputAction.CallbackContext context);

			// Token: 0x06000E34 RID: 3636
			void OnDecrementWeaponSlotIndex(InputAction.CallbackContext context);

			// Token: 0x06000E35 RID: 3637
			void OnToggleFlashlight(InputAction.CallbackContext context);

			// Token: 0x06000E36 RID: 3638
			void OnIncrementWeapon(InputAction.CallbackContext context);

			// Token: 0x06000E37 RID: 3639
			void OnDecrementWeapon(InputAction.CallbackContext context);
		}

		// Token: 0x0200028B RID: 651
		public interface IUIActions
		{
			// Token: 0x06000E38 RID: 3640
			void OnPause(InputAction.CallbackContext context);

			// Token: 0x06000E39 RID: 3641
			void OnPoint(InputAction.CallbackContext context);

			// Token: 0x06000E3A RID: 3642
			void OnClick(InputAction.CallbackContext context);

			// Token: 0x06000E3B RID: 3643
			void OnScrollWheel(InputAction.CallbackContext context);

			// Token: 0x06000E3C RID: 3644
			void OnRightClick(InputAction.CallbackContext context);

			// Token: 0x06000E3D RID: 3645
			void OnNavigate(InputAction.CallbackContext context);

			// Token: 0x06000E3E RID: 3646
			void OnSubmit(InputAction.CallbackContext context);

			// Token: 0x06000E3F RID: 3647
			void OnCancel(InputAction.CallbackContext context);

			// Token: 0x06000E40 RID: 3648
			void OnTabPrevious(InputAction.CallbackContext context);

			// Token: 0x06000E41 RID: 3649
			void OnTabNext(InputAction.CallbackContext context);

			// Token: 0x06000E42 RID: 3650
			void OnDebugHealAndBreakFree(InputAction.CallbackContext context);

			// Token: 0x06000E43 RID: 3651
			void OnAnyButton(InputAction.CallbackContext context);
		}
	}
}
