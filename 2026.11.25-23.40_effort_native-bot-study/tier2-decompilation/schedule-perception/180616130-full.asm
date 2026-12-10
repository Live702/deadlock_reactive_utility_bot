
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180616130 <.text+0x615130>:
   180616130:	48 8b c4             	mov    rax,rsp
   180616133:	57                   	push   rdi
   180616134:	48 81 ec c0 00 00 00 	sub    rsp,0xc0
   18061613b:	48 8b 3d 06 27 f3 03 	mov    rdi,QWORD PTR [rip+0x3f32706]        # 0x184548848

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180616142 <.text+0x615142>:
   180616142:	48 89 58 08          	mov    QWORD PTR [rax+0x8],rbx
   180616146:	48 8b da             	mov    rbx,rdx
   180616149:	48 89 68 10          	mov    QWORD PTR [rax+0x10],rbp
   18061614d:	41 8b e8             	mov    ebp,r8d
   180616150:	48 89 70 18          	mov    QWORD PTR [rax+0x18],rsi
   180616154:	48 8b f1             	mov    rsi,rcx
   180616157:	4c 89 60 20          	mov    QWORD PTR [rax+0x20],r12
   18061615b:	4c 89 78 e8          	mov    QWORD PTR [rax-0x18],r15
   18061615f:	4d 8b f9             	mov    r15,r9
   180616162:	48 85 ff             	test   rdi,rdi
   180616165:	74 1b                	je     0x180616182
   180616167:	48 8b 07             	mov    rax,QWORD PTR [rdi]
   18061616a:	48 8d 15 47 eb 4e 02 	lea    rdx,[rip+0x24eeb47]        # 0x182b04cb8
   180616171:	48 8b cf             	mov    rcx,rdi
   180616174:	ff 10                	call   QWORD PTR [rax]
   180616176:	48 8b 07             	mov    rax,QWORD PTR [rdi]
   180616179:	48 8b d6             	mov    rdx,rsi
   18061617c:	48 8b cf             	mov    rcx,rdi
   18061617f:	ff 50 10             	call   QWORD PTR [rax+0x10]
   180616182:	45 33 e4             	xor    r12d,r12d
   180616185:	48 85 db             	test   rbx,rbx
   180616188:	74 05                	je     0x18061618f
   18061618a:	8b 43 10             	mov    eax,DWORD PTR [rbx+0x10]
   18061618d:	eb 18                	jmp    0x1806161a7
   18061618f:	48 8b 86 d0 0e 00 00 	mov    rax,QWORD PTR [rsi+0xed0]
   180616196:	48 85 c0             	test   rax,rax
   180616199:	48 8d 48 48          	lea    rcx,[rax+0x48]
   18061619d:	49 0f 44 cc          	cmove  rcx,r12
   1806161a1:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   1806161a4:	ff 50 18             	call   QWORD PTR [rax+0x18]
   1806161a7:	85 c0                	test   eax,eax
   1806161a9:	0f 85 4c 01 00 00    	jne    0x1806162fb
   1806161af:	f3 0f 10 15 69 89 27 	movss  xmm2,DWORD PTR [rip+0x3278969]        # 0x18388eb20
   1806161b6:	03 
   1806161b7:	48 8d 4c 24 60       	lea    rcx,[rsp+0x60]
   1806161bc:	f3 0f 10 1d cc 11 3c 	movss  xmm3,DWORD PTR [rip+0x23c11cc]        # 0x1829d7390
   1806161c3:	02 
   1806161c4:	0f 28 ca             	movaps xmm1,xmm2
   1806161c7:	f3 0f 59 0d 61 11 3c 	mulss  xmm1,DWORD PTR [rip+0x23c1161]        # 0x1829d7330
   1806161ce:	02 

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

00000001806161cf <.text+0x6151cf>:
   1806161cf:	4c 89 b4 24 b8 00 00 	mov    QWORD PTR [rsp+0xb8],r14
   1806161d6:	00 
   1806161d7:	f3 0f 58 0d 21 0a 4f 	addss  xmm1,DWORD PTR [rip+0x24f0a21]        # 0x182b06c00
   1806161de:	02 
   1806161df:	e8 ac f2 fb ff       	call   0x1805d5490
   1806161e4:	48 8b 8e d0 0e 00 00 	mov    rcx,QWORD PTR [rsi+0xed0]
   1806161eb:	4c 8d 74 24 60       	lea    r14,[rsp+0x60]
   1806161f0:	4d 85 ff             	test   r15,r15
   1806161f3:	4d 0f 45 f7          	cmovne r14,r15
   1806161f7:	e8 74 ab 06 00       	call   0x180680d70
   1806161fc:	48 8b ce             	mov    rcx,rsi
   1806161ff:	48 8b d8             	mov    rbx,rax
   180616202:	e8 89 69 80 00       	call   0x180e1cb90
   180616207:	48 8b 0d ea 3b f3 03 	mov    rcx,QWORD PTR [rip+0x3f33bea]        # 0x184549df8
   18061620e:	44 8b cd             	mov    r9d,ebp
   180616211:	4c 8b c3             	mov    r8,rbx
   180616214:	4c 89 64 24 28       	mov    QWORD PTR [rsp+0x28],r12
   180616219:	48 8b d0             	mov    rdx,rax
   18061621c:	4c 89 74 24 20       	mov    QWORD PTR [rsp+0x20],r14
   180616221:	e8 2a 27 09 02       	call   0x1826a8950
   180616226:	48 85 c0             	test   rax,rax
   180616229:	0f 85 c4 00 00 00    	jne    0x1806162f3
   18061622f:	48 8b 8e d0 0e 00 00 	mov    rcx,QWORD PTR [rsi+0xed0]
   180616236:	e8 35 ab 06 00       	call   0x180680d70
   18061623b:	48 8b ce             	mov    rcx,rsi
   18061623e:	48 8b d8             	mov    rbx,rax
   180616241:	e8 4a 69 80 00       	call   0x180e1cb90
   180616246:	f3 0f 10 05 22 7f 4a 	movss  xmm0,DWORD PTR [rip+0x24a7f22]        # 0x182abe170
   18061624d:	02 
   18061624e:	48 8d 4c 24 40       	lea    rcx,[rsp+0x40]
   180616253:	4c 89 74 24 30       	mov    QWORD PTR [rsp+0x30],r14
   180616258:	83 cd 01             	or     ebp,0x1
   18061625b:	f3 0f 11 44 24 28    	movss  DWORD PTR [rsp+0x28],xmm0
   180616261:	44 8b cd             	mov    r9d,ebp
   180616264:	48 89 4c 24 20       	mov    QWORD PTR [rsp+0x20],rcx
   180616269:	4c 8b c3             	mov    r8,rbx
   18061626c:	48 8b 0d 85 3b f3 03 	mov    rcx,QWORD PTR [rip+0x3f33b85]        # 0x184549df8
   180616273:	48 8b d0             	mov    rdx,rax
   180616276:	e8 35 4e 09 02       	call   0x1826ab0b0
   18061627b:	48 85 c0             	test   rax,rax
   18061627e:	74 73                	je     0x1806162f3
   180616280:	48 8d 54 24 50       	lea    rdx,[rsp+0x50]
   180616285:	48 8b ce             	mov    rcx,rsi
   180616288:	e8 13 08 00 00       	call   0x180616aa0
   18061628d:	f3 0f 10 1d ef 10 3c 	movss  xmm3,DWORD PTR [rip+0x23c10ef]        # 0x1829d7384
   180616294:	02 
   180616295:	48 8d 54 24 40       	lea    rdx,[rsp+0x40]
   18061629a:	f3 0f 10 44 24 40    	movss  xmm0,DWORD PTR [rsp+0x40]
   1806162a0:	f2 0f 10 10          	movsd  xmm2,QWORD PTR [rax]
   1806162a4:	8b 48 08             	mov    ecx,DWORD PTR [rax+0x8]
   1806162a7:	0f 28 ca             	movaps xmm1,xmm2
   1806162aa:	f3 0f 59 cb          	mulss  xmm1,xmm3
   1806162ae:	f3 0f 58 c1          	addss  xmm0,xmm1
   1806162b2:	0f 28 ca             	movaps xmm1,xmm2
   1806162b5:	0f c6 c9 55          	shufps xmm1,xmm1,0x55
   1806162b9:	f3 0f 59 cb          	mulss  xmm1,xmm3
   1806162bd:	f3 0f 11 44 24 40    	movss  DWORD PTR [rsp+0x40],xmm0
   1806162c3:	f3 0f 10 44 24 44    	movss  xmm0,DWORD PTR [rsp+0x44]
   1806162c9:	f3 0f 58 c1          	addss  xmm0,xmm1
   1806162cd:	66 0f 6e c9          	movd   xmm1,ecx
   1806162d1:	f3 0f 59 cb          	mulss  xmm1,xmm3
   1806162d5:	48 8b ce             	mov    rcx,rsi
   1806162d8:	f3 0f 11 44 24 44    	movss  DWORD PTR [rsp+0x44],xmm0
   1806162de:	f3 0f 10 44 24 48    	movss  xmm0,DWORD PTR [rsp+0x48]
   1806162e4:	f3 0f 58 c1          	addss  xmm0,xmm1
   1806162e8:	f3 0f 11 44 24 48    	movss  DWORD PTR [rsp+0x48],xmm0
   1806162ee:	e8 6d a0 81 00       	call   0x180e30360
   1806162f3:	4c 8b b4 24 b8 00 00 	mov    r14,QWORD PTR [rsp+0xb8]
   1806162fa:	00 

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

00000001806162fb <.text+0x6152fb>:
   1806162fb:	4c 8b bc 24 b0 00 00 	mov    r15,QWORD PTR [rsp+0xb0]
   180616302:	00 
   180616303:	4c 8b a4 24 e8 00 00 	mov    r12,QWORD PTR [rsp+0xe8]
   18061630a:	00 
   18061630b:	48 8b b4 24 e0 00 00 	mov    rsi,QWORD PTR [rsp+0xe0]
   180616312:	00 
   180616313:	48 8b ac 24 d8 00 00 	mov    rbp,QWORD PTR [rsp+0xd8]
   18061631a:	00 
   18061631b:	48 8b 9c 24 d0 00 00 	mov    rbx,QWORD PTR [rsp+0xd0]
   180616322:	00 
   180616323:	48 85 ff             	test   rdi,rdi
   180616326:	74 09                	je     0x180616331

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180616328 <.text+0x615328>:
   180616328:	48 8b 07             	mov    rax,QWORD PTR [rdi]
   18061632b:	48 8b cf             	mov    rcx,rdi
   18061632e:	ff 50 08             	call   QWORD PTR [rax+0x8]
   180616331:	48 81 c4 c0 00 00 00 	add    rsp,0xc0
   180616338:	5f                   	pop    rdi
   180616339:	c3                   	ret
