
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180d3fa20(longlong *param_1,undefined8 param_2,char param_3)

{
  uint *puVar1;
  uint uVar2;
  longlong lVar3;
  longlong lVar4;
  char cVar5;
  int iVar6;
  longlong *plVar7;
  undefined4 uVar8;
  longlong *plVar9;
  undefined *puVar10;
  undefined *puVar11;
  uint *puVar12;
  undefined8 uVar13;
  undefined4 uStack_70;
  undefined4 uStack_58;
  undefined4 uStack_54;
  undefined4 uStack_50;
  undefined4 uStack_4c;
  undefined *puStack_48;
  
  lVar3 = param_1[0x18a];
  puVar12 = *(uint **)(lVar3 + 0x108);
  puVar1 = puVar12 + *(int *)(lVar3 + 0x100);
  do {
    if (puVar12 == puVar1) {
      if (param_3 != '\0') {
        (**(code **)(*(longlong *)param_1[0x1a8] + 200))
                  ((longlong *)param_1[0x1a8],*(int *)(lVar3 + 0x100),*(undefined8 *)(lVar3 + 0x108)
                  );
      }
      return;
    }
    plVar9 = (longlong *)0x0;
    uVar2 = *puVar12;
    if ((uVar2 != 0xffffffff) && (_DAT_1839cbf50 != 0)) {
      if ((uVar2 == 0xfffffffe) ||
         ((lVar4 = *(longlong *)(_DAT_1839cbf50 + (ulonglong)((uVar2 & 0x7fff) >> 9) * 8),
          lVar4 == 0 ||
          (plVar7 = (longlong *)((ulonglong)(uVar2 & 0x1ff) * 0x70 + lVar4),
          plVar7 == (longlong *)0x0)))) {
        plVar7 = plVar9;
      }
      else if (*(uint *)(plVar7 + 2) != uVar2) {
        plVar7 = plVar9;
      }
      if (((((plVar7 != (longlong *)0x0) &&
            (plVar9 = (longlong *)*plVar7, plVar9 != (longlong *)0x0)) &&
           (cVar5 = (**(code **)(*plVar9 + 0x538))(plVar9), cVar5 != '\0')) &&
          ((cVar5 = (**(code **)(*plVar9 + 0xcd8))(plVar9), cVar5 == '\0' &&
           (cVar5 = FUN_180844080(plVar9,param_1,1), cVar5 != '\0')))) &&
         (iVar6 = (**(code **)(*param_1 + 0x208))(param_1), iVar6 != 4)) {
        uVar13 = func_0x00018026b910(0x183d80600);
        FUN_1807fbad0(plVar9,uVar13,2);
      }
    }
    iVar6 = (**(code **)(*param_1 + 0x210))(param_1,plVar9);
    if (iVar6 == 1) {
      iVar6 = (**(code **)(*param_1 + 0x218))(param_1,plVar9);
      if (iVar6 < 0) {
        uStack_70 = 0x454;
        uVar8 = _DAT_183bcac68;
      }
      else if (iVar6 < 0xb) {
        uStack_70 = 0x45c;
        uVar8 = _DAT_183bcac60;
      }
      else {
        uStack_70 = 0x458;
        uVar8 = _DAT_183bcac70;
      }
LAB_180d3fc1d:
      uStack_58 = 0x82c24c40;
      uStack_54 = 1;
      uStack_50 = uStack_70;
      uStack_4c = 0;
      puStack_48 = &UNK_182c24da8;
      (**(code **)(*param_1 + 0xd50))(param_1,uVar8,&uStack_58);
    }
    else {
      if (iVar6 == 2) {
        uStack_70 = 0x462;
        uVar8 = _DAT_183bcac64;
        goto LAB_180d3fc1d;
      }
      if ((iVar6 != 3) && (iVar6 != 4)) {
        puVar11 = &UNK_1829c0fa6;
        if (*(undefined **)(plVar9[2] + 0x20) != (undefined *)0x0) {
          puVar11 = *(undefined **)(plVar9[2] + 0x20);
        }
        puVar10 = &UNK_1829c0fa6;
        if (*(undefined **)(param_1[2] + 0x20) != (undefined *)0x0) {
          puVar10 = *(undefined **)(param_1[2] + 0x20);
        }
        DevWarning(2,&UNK_182c24db8,puVar10,puVar11);
      }
    }
    puVar12 = puVar12 + 1;
  } while( true );
}

