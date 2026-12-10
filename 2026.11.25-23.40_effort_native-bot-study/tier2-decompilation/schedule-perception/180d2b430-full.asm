
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180d2b430 <.text+0xd2a430>:
   180d2b430:	40 55                	rex push rbp
   180d2b432:	57                   	push   rdi
   180d2b433:	41 56                	push   r14
   180d2b435:	48 83 ec 70          	sub    rsp,0x70
   180d2b439:	48 8d 6c 24 20       	lea    rbp,[rsp+0x20]
   180d2b43e:	48 8b 51 10          	mov    rdx,QWORD PTR [rcx+0x10]
   180d2b442:	48 8b f9             	mov    rdi,rcx
   180d2b445:	48 89 9d 80 00 00 00 	mov    QWORD PTR [rbp+0x80],rbx
   180d2b44c:	48 8d 4d 70          	lea    rcx,[rbp+0x70]
   180d2b450:	48 89 b5 88 00 00 00 	mov    QWORD PTR [rbp+0x88],rsi
   180d2b457:	8b 52 38             	mov    edx,DWORD PTR [rdx+0x38]
   180d2b45a:	e8 c1 2e ce ff       	call   0x180a0e320
   180d2b45f:	f3 0f 10 15 b5 be ca 	movss  xmm2,DWORD PTR [rip+0x1cabeb5]        # 0x1829d731c
   180d2b466:	01 
   180d2b467:	48 8d 55 70          	lea    rdx,[rbp+0x70]
   180d2b46b:	48 8d 4d 78          	lea    rcx,[rbp+0x78]
   180d2b46f:	e8 0c 6c 52 ff       	call   0x180252080
   180d2b474:	48 8b 8f 40 0d 00 00 	mov    rcx,QWORD PTR [rdi+0xd40]
   180d2b47b:	f3 0f 10 00          	movss  xmm0,DWORD PTR [rax]
   180d2b47f:	f3 0f 11 87 64 15 00 	movss  DWORD PTR [rdi+0x1564],xmm0
   180d2b486:	00 
   180d2b487:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   180d2b48a:	ff 90 d8 00 00 00    	call   QWORD PTR [rax+0xd8]
   180d2b490:	48 63 f0             	movsxd rsi,eax
   180d2b493:	85 c0                	test   eax,eax
   180d2b495:	7f 07                	jg     0x180d2b49e
   180d2b497:	33 c0                	xor    eax,eax
   180d2b499:	e9 26 01 00 00       	jmp    0x180d2b5c4
   180d2b49e:	48 8d 05 9b 97 ef 01 	lea    rax,[rip+0x1ef979b]        # 0x182c24c40
   180d2b4a5:	48 c7 45 20 8c 0a 00 	mov    QWORD PTR [rbp+0x20],0xa8c
   180d2b4ac:	00 
   180d2b4ad:	48 89 45 18          	mov    QWORD PTR [rbp+0x18],rax
   180d2b4b1:	4c 8d 45 30          	lea    r8,[rbp+0x30]
   180d2b4b5:	0f 10 45 18          	movups xmm0,XMMWORD PTR [rbp+0x18]
   180d2b4b9:	48 8d 05 a8 9a ef 01 	lea    rax,[rip+0x1ef9aa8]        # 0x182c24f68
   180d2b4c0:	45 33 f6             	xor    r14d,r14d
   180d2b4c3:	48 89 45 28          	mov    QWORD PTR [rbp+0x28],rax
   180d2b4c7:	48 8d 15 1a b9 a0 02 	lea    rdx,[rip+0x2a0b91a]        # 0x183736de8
   180d2b4ce:	f2 0f 10 4d 28       	movsd  xmm1,QWORD PTR [rbp+0x28]
   180d2b4d3:	48 8d 0d 9e 9a ef 01 	lea    rcx,[rip+0x1ef9a9e]        # 0x182c24f78
   180d2b4da:	f2 0f 11 4d 40       	movsd  QWORD PTR [rbp+0x40],xmm1
   180d2b4df:	0f 29 45 30          	movaps XMMWORD PTR [rbp+0x30],xmm0
   180d2b4e3:	ff 15 27 7d c7 01    	call   QWORD PTR [rip+0x1c77d27]        # 0x1829a3210
   180d2b4e9:	48 8b d8             	mov    rbx,rax
   180d2b4ec:	48 8b c6             	mov    rax,rsi
   180d2b4ef:	48 c1 e0 04          	shl    rax,0x4
   180d2b4f3:	48 83 c0 1f          	add    rax,0x1f
   180d2b4f7:	48 83 e0 f0          	and    rax,0xfffffffffffffff0
   180d2b4fb:	48 8d 48 0f          	lea    rcx,[rax+0xf]
   180d2b4ff:	48 3b c8             	cmp    rcx,rax
   180d2b502:	77 0a                	ja     0x180d2b50e
   180d2b504:	48 b9 f0 ff ff ff ff 	movabs rcx,0xffffffffffffff0
   180d2b50b:	ff ff 0f 
   180d2b50e:	48 83 e1 f0          	and    rcx,0xfffffffffffffff0
   180d2b512:	48 8b c1             	mov    rax,rcx
   180d2b515:	e8 c6 21 ba 01       	call   0x1828cd6e0
   180d2b51a:	48 2b e1             	sub    rsp,rcx
   180d2b51d:	89 75 10             	mov    DWORD PTR [rbp+0x10],esi
   180d2b520:	48 8d 55 00          	lea    rdx,[rbp+0x0]
   180d2b524:	c7 45 14 00 00 00 40 	mov    DWORD PTR [rbp+0x14],0x40000000
   180d2b52b:	48 8b cf             	mov    rcx,rdi
   180d2b52e:	44 89 75 00          	mov    DWORD PTR [rbp+0x0],r14d
   180d2b532:	48 8d 44 24 20       	lea    rax,[rsp+0x20]
   180d2b537:	48 83 c0 10          	add    rax,0x10
   180d2b53b:	48 83 e0 f0          	and    rax,0xfffffffffffffff0
   180d2b53f:	48 89 45 08          	mov    QWORD PTR [rbp+0x8],rax
   180d2b543:	e8 f8 9e 00 00       	call   0x180d35440
   180d2b548:	44 39 75 00          	cmp    DWORD PTR [rbp+0x0],r14d
   180d2b54c:	74 15                	je     0x180d2b563
   180d2b54e:	48 8b 07             	mov    rax,QWORD PTR [rdi]
   180d2b551:	48 8d 55 00          	lea    rdx,[rbp+0x0]
   180d2b555:	48 8b cf             	mov    rcx,rdi
   180d2b558:	ff 90 60 10 00 00    	call   QWORD PTR [rax+0x1060]
   180d2b55e:	48 8b f8             	mov    rdi,rax
   180d2b561:	eb 03                	jmp    0x180d2b566
   180d2b563:	49 8b fe             	mov    rdi,r14
   180d2b566:	8b 45 14             	mov    eax,DWORD PTR [rbp+0x14]
   180d2b569:	48 8b 55 08          	mov    rdx,QWORD PTR [rbp+0x8]
   180d2b56d:	44 89 75 00          	mov    DWORD PTR [rbp+0x0],r14d
   180d2b571:	a9 00 00 00 c0       	test   eax,0xc0000000
   180d2b576:	75 47                	jne    0x180d2b5bf
   180d2b578:	48 85 d2             	test   rdx,rdx
   180d2b57b:	74 1a                	je     0x180d2b597
   180d2b57d:	48 8b 05 94 7f c7 01 	mov    rax,QWORD PTR [rip+0x1c77f94]        # 0x1829a3518
   180d2b584:	48 8b 08             	mov    rcx,QWORD PTR [rax]
   180d2b587:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   180d2b58a:	ff 50 18             	call   QWORD PTR [rax+0x18]
   180d2b58d:	8b 45 14             	mov    eax,DWORD PTR [rbp+0x14]
   180d2b590:	49 8b d6             	mov    rdx,r14
   180d2b593:	48 89 55 08          	mov    QWORD PTR [rbp+0x8],rdx
   180d2b597:	44 89 75 10          	mov    DWORD PTR [rbp+0x10],r14d
   180d2b59b:	a9 00 00 00 c0       	test   eax,0xc0000000
   180d2b5a0:	75 1d                	jne    0x180d2b5bf
   180d2b5a2:	48 85 d2             	test   rdx,rdx
   180d2b5a5:	74 14                	je     0x180d2b5bb
   180d2b5a7:	48 8b 05 6a 7f c7 01 	mov    rax,QWORD PTR [rip+0x1c77f6a]        # 0x1829a3518
   180d2b5ae:	48 8b 08             	mov    rcx,QWORD PTR [rax]
   180d2b5b1:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   180d2b5b4:	ff 50 18             	call   QWORD PTR [rax+0x18]
   180d2b5b7:	4c 89 75 08          	mov    QWORD PTR [rbp+0x8],r14
   180d2b5bb:	44 89 75 10          	mov    DWORD PTR [rbp+0x10],r14d
   180d2b5bf:	ff d3                	call   rbx
   180d2b5c1:	48 8b c7             	mov    rax,rdi
   180d2b5c4:	48 8b 9d 80 00 00 00 	mov    rbx,QWORD PTR [rbp+0x80]
   180d2b5cb:	48 8b b5 88 00 00 00 	mov    rsi,QWORD PTR [rbp+0x88]
   180d2b5d2:	48 8d 65 50          	lea    rsp,[rbp+0x50]
   180d2b5d6:	41 5e                	pop    r14
   180d2b5d8:	5f                   	pop    rdi
   180d2b5d9:	5d                   	pop    rbp
   180d2b5da:	c3                   	ret
