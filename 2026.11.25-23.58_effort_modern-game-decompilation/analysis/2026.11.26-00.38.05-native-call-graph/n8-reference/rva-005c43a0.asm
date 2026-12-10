
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

00000001805c43a0 <.text+0x5c33a0>:
   1805c43a0:	48 89 5c 24 20       	mov    QWORD PTR [rsp+0x20],rbx
   1805c43a5:	55                   	push   rbp
   1805c43a6:	56                   	push   rsi
   1805c43a7:	57                   	push   rdi
   1805c43a8:	48 8b ec             	mov    rbp,rsp
   1805c43ab:	48 83 ec 60          	sub    rsp,0x60
   1805c43af:	48 8b d9             	mov    rbx,rcx
   1805c43b2:	48 8b f2             	mov    rsi,rdx
   1805c43b5:	41 0f bf c8          	movsx  ecx,r8w
   1805c43b9:	85 c9                	test   ecx,ecx
   1805c43bb:	0f 84 49 01 00 00    	je     0x1805c450a
   1805c43c1:	83 f9 01             	cmp    ecx,0x1
   1805c43c4:	0f 85 56 01 00 00    	jne    0x1805c4520
   1805c43ca:	f3 0f 10 4a 08       	movss  xmm1,DWORD PTR [rdx+0x8]
   1805c43cf:	0f 57 c0             	xorps  xmm0,xmm0
   1805c43d2:	33 ff                	xor    edi,edi
   1805c43d4:	0f 2e c8             	ucomiss xmm1,xmm0
   1805c43d7:	7a 06                	jp     0x1805c43df
   1805c43d9:	0f 84 2d 01 00 00    	je     0x1805c450c
   1805c43df:	48 8d 55 20          	lea    rdx,[rbp+0x20]
   1805c43e3:	48 89 7d 20          	mov    QWORD PTR [rbp+0x20],rdi
   1805c43e7:	48 8b cb             	mov    rcx,rbx
   1805c43ea:	e8 21 e6 02 00       	call   0x1805f2a10
   1805c43ef:	48 8b 53 10          	mov    rdx,QWORD PTR [rbx+0x10]
   1805c43f3:	8b 52 38             	mov    edx,DWORD PTR [rdx+0x38]
   1805c43f6:	85 c0                	test   eax,eax
   1805c43f8:	75 1b                	jne    0x1805c4415
   1805c43fa:	48 8d 4d 30          	lea    rcx,[rbp+0x30]
   1805c43fe:	e8 1d 9f 44 00       	call   0x180a0e320
   1805c4403:	f3 0f 10 45 30       	movss  xmm0,DWORD PTR [rbp+0x30]
   1805c4408:	f3 0f 11 83 5c 0e 00 	movss  DWORD PTR [rbx+0xe5c],xmm0
   1805c440f:	00 
   1805c4410:	e9 f7 00 00 00       	jmp    0x1805c450c
   1805c4415:	f3 0f 10 83 5c 0e 00 	movss  xmm0,DWORD PTR [rbx+0xe5c]
   1805c441c:	00 
   1805c441d:	48 8d 4d 20          	lea    rcx,[rbp+0x20]
   1805c4421:	f3 0f 11 45 30       	movss  DWORD PTR [rbp+0x30],xmm0
   1805c4426:	e8 f5 9e 44 00       	call   0x180a0e320
   1805c442b:	48 8d 55 30          	lea    rdx,[rbp+0x30]
   1805c442f:	48 8d 4d 20          	lea    rcx,[rbp+0x20]
   1805c4433:	e8 38 dc c8 ff       	call   0x180252070
   1805c4438:	0f 2f 46 08          	comiss xmm0,DWORD PTR [rsi+0x8]
   1805c443c:	0f 86 ca 00 00 00    	jbe    0x1805c450c

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

00000001805c4442 <.text+0x5c3442>:
   1805c4442:	4c 89 b4 24 88 00 00 	mov    QWORD PTR [rsp+0x88],r14
   1805c4449:	00 
   1805c444a:	48 8d 35 ef 15 54 02 	lea    rsi,[rip+0x25415ef]        # 0x182b05a40
   1805c4451:	4c 8d 35 b0 19 54 02 	lea    r14,[rip+0x25419b0]        # 0x182b05e08
   1805c4458:	48 c7 45 c8 28 04 00 	mov    QWORD PTR [rbp-0x38],0x428
   1805c445f:	00 
   1805c4460:	48 8d 8b 08 0e 00 00 	lea    rcx,[rbx+0xe08]
   1805c4467:	4c 89 75 d0          	mov    QWORD PTR [rbp-0x30],r14
   1805c446b:	48 8d 55 20          	lea    rdx,[rbp+0x20]
   1805c446f:	48 89 75 c0          	mov    QWORD PTR [rbp-0x40],rsi
   1805c4473:	e8 38 8a 12 00       	call   0x1806eceb0
   1805c4478:	8b 15 16 68 60 03    	mov    edx,DWORD PTR [rip+0x3606816]        # 0x183bcac94
   1805c447e:	48 8b cb             	mov    rcx,rbx
   1805c4481:	e8 fa ff 02 00       	call   0x1805f4480
   1805c4486:	84 c0                	test   al,al
   1805c4488:	75 22                	jne    0x1805c44ac
   1805c448a:	0f 10 45 c0          	movups xmm0,XMMWORD PTR [rbp-0x40]
   1805c448e:	c7 83 54 0e 00 00 03 	mov    DWORD PTR [rbx+0xe54],0x3
   1805c4495:	00 00 00 
   1805c4498:	f2 0f 10 4d d0       	movsd  xmm1,QWORD PTR [rbp-0x30]
   1805c449d:	0f 11 83 a0 0e 00 00 	movups XMMWORD PTR [rbx+0xea0],xmm0
   1805c44a4:	f2 0f 11 8b b0 0e 00 	movsd  QWORD PTR [rbx+0xeb0],xmm1
   1805c44ab:	00 
   1805c44ac:	48 8b 83 d0 0e 00 00 	mov    rax,QWORD PTR [rbx+0xed0]
   1805c44b3:	4c 8d 4d e0          	lea    r9,[rbp-0x20]
   1805c44b7:	48 85 c0             	test   rax,rax
   1805c44ba:	48 c7 45 c8 2b 04 00 	mov    QWORD PTR [rbp-0x38],0x42b
   1805c44c1:	00 
   1805c44c2:	48 89 75 c0          	mov    QWORD PTR [rbp-0x40],rsi
   1805c44c6:	ba 02 00 00 00       	mov    edx,0x2
   1805c44cb:	0f 10 45 c0          	movups xmm0,XMMWORD PTR [rbp-0x40]
   1805c44cf:	48 8d 48 48          	lea    rcx,[rax+0x48]
   1805c44d3:	4c 89 75 d0          	mov    QWORD PTR [rbp-0x30],r14
   1805c44d7:	f2 0f 10 4d d0       	movsd  xmm1,QWORD PTR [rbp-0x30]
   1805c44dc:	48 0f 44 cf          	cmove  rcx,rdi
   1805c44e0:	45 33 c0             	xor    r8d,r8d
   1805c44e3:	0f 29 45 e0          	movaps XMMWORD PTR [rbp-0x20],xmm0
   1805c44e7:	f2 0f 11 4d f0       	movsd  QWORD PTR [rbp-0x10],xmm1
   1805c44ec:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   1805c44ef:	ff 50 68             	call   QWORD PTR [rax+0x68]
   1805c44f2:	4c 8b b4 24 88 00 00 	mov    r14,QWORD PTR [rsp+0x88]
   1805c44f9:	00 
   1805c44fa:	48 8b 9c 24 98 00 00 	mov    rbx,QWORD PTR [rsp+0x98]
   1805c4501:	00 
   1805c4502:	48 83 c4 60          	add    rsp,0x60
   1805c4506:	5f                   	pop    rdi
   1805c4507:	5e                   	pop    rsi
   1805c4508:	5d                   	pop    rbp
   1805c4509:	c3                   	ret

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

00000001805c450a <.text+0x5c350a>:
   1805c450a:	33 ff                	xor    edi,edi
   1805c450c:	48 8b 03             	mov    rax,QWORD PTR [rbx]
   1805c450f:	48 8d 55 20          	lea    rdx,[rbp+0x20]
   1805c4513:	48 8b cb             	mov    rcx,rbx
   1805c4516:	48 89 7d 20          	mov    QWORD PTR [rbp+0x20],rdi
   1805c451a:	ff 90 90 0e 00 00    	call   QWORD PTR [rax+0xe90]
   1805c4520:	48 8b 9c 24 98 00 00 	mov    rbx,QWORD PTR [rsp+0x98]
   1805c4527:	00 
   1805c4528:	48 83 c4 60          	add    rsp,0x60
   1805c452c:	5f                   	pop    rdi
   1805c452d:	5e                   	pop    rsi
   1805c452e:	5d                   	pop    rbp
   1805c452f:	c3                   	ret
