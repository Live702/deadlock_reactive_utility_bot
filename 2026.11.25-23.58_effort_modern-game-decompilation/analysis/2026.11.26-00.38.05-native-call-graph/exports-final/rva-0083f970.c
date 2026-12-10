
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

undefined8 * FUN_18083f970(longlong param_1,undefined8 *param_2)

{
  longlong lVar1;
  int iVar2;
  char cVar3;
  undefined8 uVar4;
  float fVar5;
  undefined8 auStackX_18 [2];
  
  auStackX_18[0] = 0;
  iVar2 = *(int *)(_DAT_183c62538 + 0x58);
  if (-1 < iVar2) {
    if ((iVar2 == 0) || (uVar4 = _DAT_183c62970, iVar2 != 1)) {
      uVar4 = _DAT_183c62978;
    }
    *param_2 = uVar4;
    return param_2;
  }
  cVar3 = FUN_18081a2b0(*(undefined8 *)(param_1 + 0x1870));
  if ((cVar3 == '\0') && (*(int *)(_DAT_184320808 + 0xfc) != 6)) {
    cVar3 = (**(code **)(**(longlong **)(param_1 + 0x1868) + 0x530))();
    if (cVar3 != '\0') {
      if (*(char *)(param_1 + 0x1898) != '\0') {
        *param_2 = _DAT_183c62900;
        return param_2;
      }
      FUN_1808411c0(*(undefined8 *)(param_1 + 0x1870));
      cVar3 = func_0x000180e202f0(*(undefined8 *)(param_1 + 0x1868),0x34);
      if (cVar3 != '\0') {
        fVar5 = (float)FUN_180782760(*(undefined8 *)(param_1 + 0x1868));
        if (fVar5 < _DAT_182b14a6c) goto LAB_18083f9cd;
      }
      lVar1 = param_1 + 0x1714;
      cVar3 = FUN_1807f51e0(param_1,lVar1,auStackX_18);
      if (cVar3 == '\0') {
        if (*(short *)(param_1 + 0x1890) == -1) {
          cVar3 = FUN_1807f38d0(param_1,lVar1);
          if (cVar3 == '\0') {
            cVar3 = func_0x000180e202f0(*(undefined8 *)(param_1 + 0x1868),0x59);
            if (cVar3 == '\0') {
              cVar3 = FUN_1807f5970(param_1,lVar1);
              if (cVar3 == '\0') {
                cVar3 = FUN_1807f5780(param_1,lVar1);
                if (cVar3 == '\0') {
                  cVar3 = FUN_1807f32c0(param_1,lVar1);
                  if (cVar3 == '\0') {
                    cVar3 = FUN_1807f3050(param_1,lVar1);
                    if (cVar3 == '\0') {
                      if (*(int *)(*(longlong *)(param_1 + 0x1870) + 0x4998) == 2) {
                        cVar3 = FUN_1807f4fa0(param_1,lVar1);
                        if (cVar3 != '\0') {
                          auStackX_18[0] = _DAT_183c62918;
                          goto LAB_18083fbb5;
                        }
                      }
                      cVar3 = FUN_1807f54a0(param_1,lVar1);
                      if (cVar3 == '\0') {
                        cVar3 = FUN_1807f4fa0(param_1,lVar1);
                        auStackX_18[0] = _DAT_183c62930;
                        if (cVar3 == '\0') {
                          auStackX_18[0] = _DAT_183c628f8;
                        }
                      }
                      else {
                        auStackX_18[0] = _DAT_183c62958;
                      }
                    }
                    else {
                      auStackX_18[0] = _DAT_183c62908;
                    }
                  }
                  else {
                    auStackX_18[0] = _DAT_183c62968;
                  }
                }
                else {
                  auStackX_18[0] = _DAT_183c62960;
                }
              }
              else {
                *(undefined1 *)(param_1 + 0x1720) = 0;
                auStackX_18[0] = _DAT_183c62940;
              }
            }
            else {
              auStackX_18[0] = _DAT_183c62938;
            }
          }
          else {
            auStackX_18[0] = _DAT_183c62948;
          }
        }
        else {
          auStackX_18[0] = _DAT_183c62910;
        }
      }
      else {
        *(undefined1 *)(param_1 + 0x1720) = 1;
      }
LAB_18083fbb5:
      *param_2 = auStackX_18[0];
      return param_2;
    }
  }
LAB_18083f9cd:
  *param_2 = _DAT_183c628f0;
  return param_2;
}

