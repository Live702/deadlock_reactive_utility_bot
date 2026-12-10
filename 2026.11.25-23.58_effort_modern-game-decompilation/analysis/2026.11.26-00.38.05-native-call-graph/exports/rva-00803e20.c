
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

longlong * FUN_180803e20(longlong param_1)

{
  char cVar1;
  longlong *plVar2;
  longlong lVar3;
  float *pfVar4;
  float *pfVar5;
  undefined8 *puVar6;
  float fVar7;
  float fStackX_8;
  undefined4 uStackX_c;
  
  plVar2 = (longlong *)0x0;
  cVar1 = FUN_180844540();
  if (cVar1 != '\0') {
    plVar2 = (longlong *)func_0x0001805efdd0(param_1);
  }
  lVar3 = (**(code **)(**(longlong **)(param_1 + 0x1868) + 0x648))();
  if (lVar3 != 0) {
    func_0x0001806ece40(param_1 + 0xe08,&fStackX_8,0);
    fVar7 = _DAT_1829d740c;
    lVar3 = CONCAT44(uStackX_c,fStackX_8);
    if (((lVar3 == _DAT_183c62930) || (lVar3 == _DAT_183c628f8)) || (lVar3 == _DAT_183c62908)) {
      if (plVar2 != (longlong *)0x0) {
        cVar1 = (**(code **)(*plVar2 + 0x530))(plVar2);
        if (cVar1 != '\0') {
          pfVar4 = (float *)FUN_180e1cb90(plVar2);
          pfVar5 = (float *)FUN_180e1cb90(param_1);
          fStackX_8 = (pfVar4[1] - pfVar5[1]) * (pfVar4[1] - pfVar5[1]) +
                      (*pfVar4 - *pfVar5) * (*pfVar4 - *pfVar5);
          fVar7 = SQRT(fStackX_8);
        }
      }
      FUN_1807faa30(*(undefined8 *)(param_1 + 0x1870),&fStackX_8,fVar7);
      if ((((fStackX_8 != -NAN) && (_DAT_1839cbf50 != 0)) &&
          ((fStackX_8 != -NAN &&
           ((lVar3 = *(longlong *)
                      (_DAT_1839cbf50 + (ulonglong)(((uint)fStackX_8 & 0x7fff) >> 9) * 8),
            lVar3 != 0 && (lVar3 = (ulonglong)((uint)fStackX_8 & 0x1ff) * 0x70 + lVar3, lVar3 != 0))
           )))) && (*(float *)(lVar3 + 0x10) == fStackX_8)) {
        if ((fStackX_8 != -NAN) &&
           (puVar6 = (undefined8 *)
                     ((ulonglong)((uint)fStackX_8 & 0x1ff) * 0x70 +
                     *(longlong *)
                      (_DAT_1839cbf50 + (ulonglong)(((uint)fStackX_8 & 0x7fff) >> 9) * 8)),
           *(float *)(puVar6 + 2) == fStackX_8)) {
          return (longlong *)*puVar6;
        }
        plVar2 = (longlong *)0x0;
      }
    }
  }
  return plVar2;
}

