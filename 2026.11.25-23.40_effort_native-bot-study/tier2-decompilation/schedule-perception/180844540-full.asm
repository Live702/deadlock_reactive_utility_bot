
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180844540 <.text+0x843540>:
   180844540:	48 89 5c 24 08       	mov    QWORD PTR [rsp+0x8],rbx
   180844545:	57                   	push   rdi
   180844546:	48 83 ec 40          	sub    rsp,0x40
   18084454a:	48 8b f9             	mov    rdi,rcx
   18084454d:	e8 7e b8 da ff       	call   0x1805efdd0
   180844552:	48 85 c0             	test   rax,rax
   180844555:	0f 84 55 01 00 00    	je     0x1808446b0
   18084455b:	48 8b 57 10          	mov    rdx,QWORD PTR [rdi+0x10]
   18084455f:	48 8d 4c 24 58       	lea    rcx,[rsp+0x58]
   180844564:	8b 52 38             	mov    edx,DWORD PTR [rdx+0x38]
   180844567:	e8 b4 9d 1c 00       	call   0x180a0e320
   18084456c:	48 8d 97 80 18 00 00 	lea    rdx,[rdi+0x1880]
   180844573:	48 8d 4c 24 58       	lea    rcx,[rsp+0x58]
   180844578:	e8 f3 da a0 ff       	call   0x180252070
   18084457d:	48 8b 87 20 03 00 00 	mov    rax,QWORD PTR [rdi+0x320]
   180844584:	f3 0f 10 88 b4 0c 00 	movss  xmm1,DWORD PTR [rax+0xcb4]
   18084458b:	00 
   18084458c:	0f 2f c8             	comiss xmm1,xmm0
   18084458f:	0f 87 0e 01 00 00    	ja     0x1808446a3
   180844595:	48 8b 9f 68 18 00 00 	mov    rbx,QWORD PTR [rdi+0x1868]
   18084459c:	48 81 c3 e0 10 00 00 	add    rbx,0x10e0
   1808445a3:	74 21                	je     0x1808445c6
   1808445a5:	48 8b cb             	mov    rcx,rbx
   1808445a8:	e8 33 31 d1 ff       	call   0x1805576e0
   1808445ad:	84 c0                	test   al,al
   1808445af:	0f 85 ee 00 00 00    	jne    0x1808446a3
   1808445b5:	48 8b cb             	mov    rcx,rbx
   1808445b8:	e8 33 16 d0 ff       	call   0x180545bf0
   1808445bd:	48 85 c0             	test   rax,rax
   1808445c0:	0f 85 dd 00 00 00    	jne    0x1808446a3
   1808445c6:	48 8b cf             	mov    rcx,rdi

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

00000001808445c9 <.text+0x8435c9>:
   1808445c9:	0f 29 74 24 30       	movaps XMMWORD PTR [rsp+0x30],xmm6
   1808445ce:	e8 fd b7 da ff       	call   0x1805efdd0
   1808445d3:	48 8b c8             	mov    rcx,rax
   1808445d6:	e8 b5 85 5d 00       	call   0x180e1cb90
   1808445db:	48 8b cf             	mov    rcx,rdi
   1808445de:	48 8b d8             	mov    rbx,rax
   1808445e1:	e8 aa 85 5d 00       	call   0x180e1cb90
   1808445e6:	f3 0f 10 03          	movss  xmm0,DWORD PTR [rbx]
   1808445ea:	f3 0f 10 53 04       	movss  xmm2,DWORD PTR [rbx+0x4]
   1808445ef:	f2 0f 10 18          	movsd  xmm3,QWORD PTR [rax]
   1808445f3:	8b 48 08             	mov    ecx,DWORD PTR [rax+0x8]
   1808445f6:	f3 0f 5c c3          	subss  xmm0,xmm3
   1808445fa:	48 8b 87 20 03 00 00 	mov    rax,QWORD PTR [rdi+0x320]
   180844601:	0f 28 cb             	movaps xmm1,xmm3
   180844604:	0f c6 c9 55          	shufps xmm1,xmm1,0x55
   180844608:	f3 0f 5c d1          	subss  xmm2,xmm1
   18084460c:	89 4c 24 28          	mov    DWORD PTR [rsp+0x28],ecx
   180844610:	48 8d 4c 24 58       	lea    rcx,[rsp+0x58]
   180844615:	f2 0f 11 5c 24 20    	movsd  QWORD PTR [rsp+0x20],xmm3
   18084461b:	f3 0f 10 b0 6c 0c 00 	movss  xmm6,DWORD PTR [rax+0xc6c]
   180844622:	00 
   180844623:	f3 0f 11 44 24 58    	movss  DWORD PTR [rsp+0x58],xmm0
   180844629:	f3 0f 11 54 24 5c    	movss  DWORD PTR [rsp+0x5c],xmm2
   18084462f:	e8 bc 2f a5 ff       	call   0x1802975f0
   180844634:	f3 0f 59 f6          	mulss  xmm6,xmm6
   180844638:	0f 2f c6             	comiss xmm0,xmm6
   18084463b:	0f 28 74 24 30       	movaps xmm6,XMMWORD PTR [rsp+0x30]
   180844640:	77 6e                	ja     0x1808446b0

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180844642 <.text+0x843642>:
   180844642:	48 8b cf             	mov    rcx,rdi
   180844645:	e8 86 b7 da ff       	call   0x1805efdd0
   18084464a:	48 8b 8f 68 18 00 00 	mov    rcx,QWORD PTR [rdi+0x1868]
   180844651:	48 8b d8             	mov    rbx,rax
   180844654:	48 8b 11             	mov    rdx,QWORD PTR [rcx]
   180844657:	4c 8b 82 c8 05 00 00 	mov    r8,QWORD PTR [rdx+0x5c8]
   18084465e:	48 8d 54 24 20       	lea    rdx,[rsp+0x20]
   180844663:	41 ff d0             	call   r8
   180844666:	41 b0 01             	mov    r8b,0x1
   180844669:	48 8b d3             	mov    rdx,rbx
   18084466c:	48 8b c8             	mov    rcx,rax
   18084466f:	e8 ac 57 3f 00       	call   0x180c39e20
   180844674:	84 c0                	test   al,al
   180844676:	74 38                	je     0x1808446b0
   180844678:	48 8d 8f 08 0e 00 00 	lea    rcx,[rdi+0xe08]
   18084467f:	45 33 c0             	xor    r8d,r8d
   180844682:	48 8d 54 24 60       	lea    rdx,[rsp+0x60]
   180844687:	e8 b4 87 ea ff       	call   0x1806ece40
   18084468c:	48 8b 44 24 60       	mov    rax,QWORD PTR [rsp+0x60]
   180844691:	48 3b 05 88 e2 41 03 	cmp    rax,QWORD PTR [rip+0x341e288]        # 0x183c62920
   180844698:	74 16                	je     0x1808446b0
   18084469a:	48 3b 05 87 e2 41 03 	cmp    rax,QWORD PTR [rip+0x341e287]        # 0x183c62928
   1808446a1:	74 0d                	je     0x1808446b0
   1808446a3:	b0 01                	mov    al,0x1
   1808446a5:	48 8b 5c 24 50       	mov    rbx,QWORD PTR [rsp+0x50]
   1808446aa:	48 83 c4 40          	add    rsp,0x40
   1808446ae:	5f                   	pop    rdi
   1808446af:	c3                   	ret
   1808446b0:	48 8b 5c 24 50       	mov    rbx,QWORD PTR [rsp+0x50]
   1808446b5:	32 c0                	xor    al,al
   1808446b7:	48 83 c4 40          	add    rsp,0x40
   1808446bb:	5f                   	pop    rdi
   1808446bc:	c3                   	ret
