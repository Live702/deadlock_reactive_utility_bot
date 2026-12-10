
bot-6883/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

000000018067d270 <.text+0x67c270>:
   18067d270:	4c 8b dc             	mov    r11,rsp
   18067d273:	49 89 5b 10          	mov    QWORD PTR [r11+0x10],rbx
   18067d277:	49 89 73 18          	mov    QWORD PTR [r11+0x18],rsi
   18067d27b:	57                   	push   rdi
   18067d27c:	48 83 ec 70          	sub    rsp,0x70
   18067d280:	49 c7 43 b0 91 01 00 	mov    QWORD PTR [r11-0x50],0x191
   18067d287:	00 
   18067d288:	48 8d 05 11 f5 4b 02 	lea    rax,[rip+0x24bf511]        # 0x182b3c7a0
   18067d28f:	49 89 43 a8          	mov    QWORD PTR [r11-0x58],rax
   18067d293:	4d 8d 43 c8          	lea    r8,[r11-0x38]
   18067d297:	48 8d 05 52 c1 4a 02 	lea    rax,[rip+0x24ac152]        # 0x182b293f0
   18067d29e:	0f 29 74 24 60       	movaps XMMWORD PTR [rsp+0x60],xmm6
   18067d2a3:	49 89 43 b8          	mov    QWORD PTR [r11-0x48],rax
   18067d2a7:	48 8b da             	mov    rbx,rdx
   18067d2aa:	0f 10 44 24 20       	movups xmm0,XMMWORD PTR [rsp+0x20]
   18067d2af:	49 8d 53 08          	lea    rdx,[r11+0x8]
   18067d2b3:	41 8b f1             	mov    esi,r9d
   18067d2b6:	f2 0f 10 4c 24 30    	movsd  xmm1,QWORD PTR [rsp+0x30]
   18067d2bc:	0f 28 f2             	movaps xmm6,xmm2
   18067d2bf:	0f 29 44 24 40       	movaps XMMWORD PTR [rsp+0x40],xmm0
   18067d2c4:	48 8b f9             	mov    rdi,rcx
   18067d2c7:	49 c7 43 08 00 00 00 	mov    QWORD PTR [r11+0x8],0x0
   18067d2ce:	00 
   18067d2cf:	f2 0f 11 4c 24 50    	movsd  QWORD PTR [rsp+0x50],xmm1
   18067d2d5:	e8 e6 08 00 00       	call   0x18067dbc0
   18067d2da:	48 8d 05 e7 c0 4a 02 	lea    rax,[rip+0x24ac0e7]        # 0x182b293c8
   18067d2e1:	66 c7 87 58 02 00 00 	mov    WORD PTR [rdi+0x258],0x8
   18067d2e8:	08 00 
   18067d2ea:	48 8d 8f 60 02 00 00 	lea    rcx,[rdi+0x260]
   18067d2f1:	48 89 07             	mov    QWORD PTR [rdi],rax
   18067d2f4:	e8 a7 0d 00 00       	call   0x18067e0a0
   18067d2f9:	48 c7 87 28 04 00 00 	mov    QWORD PTR [rdi+0x428],0x0
   18067d300:	00 00 00 00 
   18067d304:	4c 8d 5c 24 70       	lea    r11,[rsp+0x70]
   18067d309:	48 8b 03             	mov    rax,QWORD PTR [rbx]
   18067d30c:	81 ce 00 c0 02 00    	or     esi,0x2c000
   18067d312:	49 8b 5b 18          	mov    rbx,QWORD PTR [r11+0x18]
   18067d316:	48 89 47 08          	mov    QWORD PTR [rdi+0x8],rax
   18067d31a:	48 8b 84 24 a0 00 00 	mov    rax,QWORD PTR [rsp+0xa0]
   18067d321:	00 
   18067d322:	f3 0f 11 b7 ec 01 00 	movss  DWORD PTR [rdi+0x1ec],xmm6
   18067d329:	00 
   18067d32a:	0f 28 74 24 60       	movaps xmm6,XMMWORD PTR [rsp+0x60]
   18067d32f:	89 b7 70 01 00 00    	mov    DWORD PTR [rdi+0x170],esi
   18067d335:	0f 10 00             	movups xmm0,XMMWORD PTR [rax]
   18067d338:	49 8b 73 20          	mov    rsi,QWORD PTR [r11+0x20]
   18067d33c:	f2 0f 10 48 10       	movsd  xmm1,QWORD PTR [rax+0x10]
   18067d341:	48 8b c7             	mov    rax,rdi
   18067d344:	0f 11 87 88 01 00 00 	movups XMMWORD PTR [rdi+0x188],xmm0
   18067d34b:	f2 0f 11 8f 98 01 00 	movsd  QWORD PTR [rdi+0x198],xmm1
   18067d352:	00 
   18067d353:	49 8b e3             	mov    rsp,r11
   18067d356:	5f                   	pop    rdi
   18067d357:	c3                   	ret
