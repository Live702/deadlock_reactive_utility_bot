
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

undefined8 FUN_180830f10(longlong param_1)

{
  undefined4 uVar1;
  uint uVar2;
  longlong lVar3;
  char cVar4;
  int iVar5;
  longlong *plVar6;
  longlong lVar7;
  float *pfVar8;
  undefined8 uVar9;
  undefined8 *puVar10;
  uint uVar11;
  float extraout_XMM0_Da;
  float fVar12;
  float fVar13;
  float fStackX_10;
  float fStackX_14;
  
  if ((*(char *)(_DAT_183c62870 + 0x58) == '\0') &&
     ((((*(longlong *)(param_1 + 0x1868) == 0 ||
        (cVar4 = func_0x000180e202f0(*(longlong *)(param_1 + 0x1868),0xe), cVar4 == '\0')) &&
       (plVar6 = (longlong *)FUN_18026e850(*(undefined8 *)(param_1 + 0x1868)),
       plVar6 != (longlong *)0x0)) && (*(char *)((longlong)plVar6 + 0x1624) == '\0')))) {
    lVar7 = plVar6[0x2bf];
    iVar5 = (**(code **)(*plVar6 + 0xbc8))(plVar6);
    fVar13 = (float)(int)lVar7 / (float)iVar5;
    if ((_DAT_1829d7304 <= fVar13) &&
       ((lVar7 = func_0x0001805efdd0(param_1), lVar7 != 0 || (_DAT_1829d7354 <= fVar13)))) {
      lVar7 = func_0x0001805efdd0(param_1);
      if (lVar7 != 0) {
        if (fVar13 < *(float *)(*(longlong *)(param_1 + 800) + 0xc98)) {
          pfVar8 = (float *)FUN_180e1cb90(param_1);
          uVar9 = func_0x0001805efdd0(param_1);
          puVar10 = (undefined8 *)FUN_180e1cb90(uVar9);
          fStackX_10 = *pfVar8 - (float)*puVar10;
          fStackX_14 = pfVar8[1] - (float)((ulonglong)*puVar10 >> 0x20);
          fVar12 = *(float *)(*(longlong *)(param_1 + 800) + 0xc94);
          func_0x0001802975f0(&fStackX_10);
          if (fVar12 * fVar12 < extraout_XMM0_Da) goto LAB_180830fac;
        }
        lVar7 = func_0x000180d34560(param_1);
        uVar11 = *(uint *)(lVar7 + 0x48);
        if ((uVar11 == 0xffffffff) || (_DAT_1839cbf50 == 0)) {
LAB_1808310d1:
          fVar12 = _DAT_1829d73f8;
          if (*(float *)(lVar7 + 0x4c) != _DAT_1829d73f8) {
            FUN_180a0e320(&fStackX_10,
                          *(undefined4 *)(*(longlong *)(*(longlong *)(lVar7 + 0x38) + 0x10) + 0x38))
            ;
            fVar12 = (float)func_0x000180252070(&fStackX_10,lVar7 + 0x4c);
          }
        }
        else {
          if ((uVar11 == 0xfffffffe) ||
             ((lVar3 = *(longlong *)(_DAT_1839cbf50 + (ulonglong)((uVar11 & 0x7fff) >> 9) * 8),
              lVar3 == 0 ||
              (plVar6 = (longlong *)((ulonglong)(uVar11 & 0x1ff) * 0x70 + lVar3),
              plVar6 == (longlong *)0x0)))) {
            plVar6 = (longlong *)0x0;
          }
          else if (*(uint *)(plVar6 + 2) != uVar11) {
            plVar6 = (longlong *)0x0;
          }
          if ((plVar6 == (longlong *)0x0) || (*plVar6 == 0)) goto LAB_1808310d1;
          fVar12 = 0.0;
        }
        if ((fVar13 < *(float *)(*(longlong *)(param_1 + 800) + 0xc9c)) &&
           (pfVar8 = (float *)(*(longlong *)(param_1 + 800) + 0xca0),
           *pfVar8 <= fVar12 && fVar12 != *pfVar8)) goto LAB_180830fac;
      }
      uVar9 = *(undefined8 *)(param_1 + 0x1870);
      uVar1 = *(undefined4 *)(*(longlong *)(param_1 + 800) + 0xca4);
      lVar7 = func_0x0001805efdd0(param_1);
      if ((lVar7 == 0) || (lVar7 = *(longlong *)(lVar7 + 0x10), lVar7 == 0)) {
        uVar11 = 0xffffffff;
      }
      else {
        uVar2 = *(uint *)(lVar7 + 0x10);
        uVar11 = 0x7fff;
        if (uVar2 != 0xffffffff) {
          uVar11 = uVar2 & 0x7fff;
        }
        uVar11 = ((uVar2 >> 0xf) - (*(uint *)(lVar7 + 0x30) & 1)) * 0x8000 | uVar11;
      }
      cVar4 = FUN_1807dedc0(uVar9,uVar11,uVar1);
      if (cVar4 == '\0') goto LAB_180831195;
    }
LAB_180830fac:
    *(ulonglong *)(param_1 + 0x1738) = *(ulonglong *)(param_1 + 0x1738) | 0x2000;
    uVar9 = 1;
  }
  else {
LAB_180831195:
    uVar9 = 0;
  }
  return uVar9;
}

