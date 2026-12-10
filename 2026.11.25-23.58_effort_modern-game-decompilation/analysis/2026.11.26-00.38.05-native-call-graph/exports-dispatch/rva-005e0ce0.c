
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805e0ce0(longlong *param_1)

{
  uint uVar1;
  int iVar2;
  longlong lVar3;
  longlong lVar4;
  char cVar5;
  longlong *plVar6;
  int *piVar7;
  float *pfVar8;
  undefined4 *puVar9;
  undefined8 uVar10;
  longlong lVar11;
  longlong lVar12;
  float fVar13;
  float fVar14;
  undefined1 auStackX_8 [8];
  undefined1 auStackX_10 [8];
  float fStack_78;
  float fStack_74;
  float fStack_70;
  undefined8 uStack_68;
  undefined4 uStack_60;
  undefined *apuStack_58 [8];
  
  lVar4 = param_1[0x185];
  if (0 < (longlong)(int)lVar4) {
    lVar11 = 0;
    lVar12 = _DAT_1839cbf50;
    do {
      uVar1 = *(uint *)(param_1[0x186] + lVar11 * 4);
      if ((uVar1 != 0xffffffff) && (lVar12 != 0)) {
        if ((uVar1 == 0xfffffffe) ||
           ((lVar3 = *(longlong *)(lVar12 + (ulonglong)((uVar1 & 0x7fff) >> 9) * 8), lVar3 == 0 ||
            (plVar6 = (longlong *)((ulonglong)(uVar1 & 0x1ff) * 0x70 + lVar3),
            plVar6 == (longlong *)0x0)))) {
          plVar6 = (longlong *)0x0;
        }
        else if (*(uint *)(plVar6 + 2) != uVar1) {
          plVar6 = (longlong *)0x0;
        }
        if ((plVar6 != (longlong *)0x0) && (lVar3 = *plVar6, lVar3 != 0)) {
          FUN_180e08610(auStackX_8,lVar3);
          FUN_180609ff0(lVar3);
          func_0x000180e090f0(auStackX_8);
          lVar12 = _DAT_1839cbf50;
        }
      }
      lVar11 = lVar11 + 1;
    } while (lVar11 < (int)lVar4);
  }
  FUN_180609ff0(param_1);
  piVar7 = (int *)func_0x000180e1f5f0(param_1,auStackX_8,0);
  if (*piVar7 != -1) {
    return;
  }
  iVar2 = *(int *)((longlong)param_1 + 0x10fc);
  if (iVar2 != 0) {
    if (iVar2 == 1) {
      uVar10 = 0x183bca7c0;
      goto LAB_1805e0e2e;
    }
    if (iVar2 == 2) {
      uVar10 = 0x183bca7d0;
      goto LAB_1805e0e2e;
    }
    if (iVar2 == 3) {
      uVar10 = 0x183bca7e0;
      goto LAB_1805e0e2e;
    }
  }
  uVar10 = 0x183bca7b0;
LAB_1805e0e2e:
  fVar13 = (float)func_0x00018026b910(uVar10);
  cVar5 = (**(code **)(*param_1 + 0xbd0))(param_1);
  if (cVar5 != '\0') {
    fVar14 = (float)RandomFloat(_DAT_1829d734c,_DAT_182b06bd4);
    fVar13 = fVar13 * fVar14;
  }
  if (*(char *)(_DAT_183bca788 + 0x58) != '\0') {
    pfVar8 = (float *)FUN_180e1cb90(param_1);
    cVar5 = (**(code **)(*param_1 + 0xbd0))(param_1);
    if (cVar5 == '\0') {
      fStack_70 = _DAT_182abe140;
    }
    else {
      fStack_70 = 0.0;
    }
    fStack_74 = pfVar8[1] + 0.0;
    fStack_70 = fStack_70 + pfVar8[2];
    fStack_78 = *pfVar8 + 0.0;
    func_0x000181ce3900(apuStack_58);
    apuStack_58[0] = &UNK_1829c9b78;
    FUN_181ce4f90(apuStack_58,&fStack_78);
    uStack_68 = 0;
    uStack_60 = 0;
    FUN_1821ede50(apuStack_58,0,&fStack_78,1,1,&uStack_68);
  }
  FUN_180a0e320(auStackX_8,*(undefined4 *)(param_1[2] + 0x38));
  puVar9 = (undefined4 *)func_0x000180252080(auStackX_10,auStackX_8,fVar13);
  FUN_180e31890(param_1,*puVar9,0);
  return;
}

