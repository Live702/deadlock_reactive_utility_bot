
bot-6883/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

00000001806952f0 <.text+0x6942f0>:
   1806952f0:	48 8b c4             	mov    rax,rsp
   1806952f3:	44 89 48 20          	mov    DWORD PTR [rax+0x20],r9d
   1806952f7:	55                   	push   rbp
   1806952f8:	41 57                	push   r15
   1806952fa:	48 8d 68 d8          	lea    rbp,[rax-0x28]
   1806952fe:	48 81 ec 18 01 00 00 	sub    rsp,0x118
   180695305:	4c 8b 3d bc d0 ee 03 	mov    r15,QWORD PTR [rip+0x3eed0bc]        # 0x1845823c8
   18069530c:	48 89 58 10          	mov    QWORD PTR [rax+0x10],rbx
   180695310:	48 8b 59 38          	mov    rbx,QWORD PTR [rcx+0x38]
   180695314:	48 89 70 e8          	mov    QWORD PTR [rax-0x18],rsi
   180695318:	41 8b f1             	mov    esi,r9d
   18069531b:	48 89 78 e0          	mov    QWORD PTR [rax-0x20],rdi
   18069531f:	48 8b f9             	mov    rdi,rcx
   180695322:	4c 89 68 d0          	mov    QWORD PTR [rax-0x30],r13
   180695326:	4c 8b ea             	mov    r13,rdx
   180695329:	0f 29 70 b8          	movaps XMMWORD PTR [rax-0x48],xmm6
   18069532d:	0f 28 f2             	movaps xmm6,xmm2
   180695330:	44 0f 29 90 78 ff ff 	movaps XMMWORD PTR [rax-0x88],xmm10
   180695337:	ff 
   180695338:	4d 85 ff             	test   r15,r15
   18069533b:	74 1b                	je     0x180695358
   18069533d:	49 8b 07             	mov    rax,QWORD PTR [r15]
   180695340:	48 8d 15 b9 78 4a 02 	lea    rdx,[rip+0x24a78b9]        # 0x182b3cc00
   180695347:	49 8b cf             	mov    rcx,r15
   18069534a:	ff 10                	call   QWORD PTR [rax]
   18069534c:	49 8b 07             	mov    rax,QWORD PTR [r15]
   18069534f:	48 8b d3             	mov    rdx,rbx
   180695352:	49 8b cf             	mov    rcx,r15
   180695355:	ff 50 10             	call   QWORD PTR [rax+0x10]
   180695358:	48 8b 4f 38          	mov    rcx,QWORD PTR [rdi+0x38]
   18069535c:	48 8b 89 e0 03 00 00 	mov    rcx,QWORD PTR [rcx+0x3e0]
   180695363:	e8 d8 e7 53 00       	call   0x180bd3b40
   180695368:	f3 0f 59 f0          	mulss  xmm6,xmm0
   18069536c:	48 8d 55 30          	lea    rdx,[rbp+0x30]
   180695370:	48 8d 4d 40          	lea    rcx,[rbp+0x40]
   180695374:	c7 45 30 00 00 80 3f 	mov    DWORD PTR [rbp+0x30],0x3f800000
   18069537b:	f3 0f 11 75 40       	movss  DWORD PTR [rbp+0x40],xmm6
   180695380:	e8 eb 4f bb ff       	call   0x18024a370
   180695385:	48 8b 8f 98 00 00 00 	mov    rcx,QWORD PTR [rdi+0x98]
   18069538c:	44 0f 28 d0          	movaps xmm10,xmm0
   180695390:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   180695393:	ff 50 40             	call   QWORD PTR [rax+0x40]
   180695396:	83 f8 02             	cmp    eax,0x2
   180695399:	74 38                	je     0x1806953d3
   18069539b:	48 8b 8f 98 00 00 00 	mov    rcx,QWORD PTR [rdi+0x98]
   1806953a2:	33 d2                	xor    edx,edx
   1806953a4:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   1806953a7:	ff 90 e8 00 00 00    	call   QWORD PTR [rax+0xe8]
   1806953ad:	84 c0                	test   al,al
   1806953af:	74 22                	je     0x1806953d3
   1806953b1:	48 8b 8f 98 00 00 00 	mov    rcx,QWORD PTR [rdi+0x98]
   1806953b8:	e8 a3 b6 04 00       	call   0x1806e0a60
   1806953bd:	66 85 c0             	test   ax,ax
   1806953c0:	74 11                	je     0x1806953d3
   1806953c2:	41 b8 02 00 00 00    	mov    r8d,0x2
   1806953c8:	0f b7 d0             	movzx  edx,ax
   1806953cb:	48 8b cf             	mov    rcx,rdi
   1806953ce:	e8 cd 0e 00 00       	call   0x1806962a0
   1806953d3:	48 8b 05 de be 5a 03 	mov    rax,QWORD PTR [rip+0x35abede]        # 0x183c412b8
   1806953da:	80 78 58 00          	cmp    BYTE PTR [rax+0x58],0x0
   1806953de:	74 18                	je     0x1806953f8
   1806953e0:	48 8b 8f 98 00 00 00 	mov    rcx,QWORD PTR [rdi+0x98]
   1806953e7:	f3 0f 10 0d d1 61 36 	movss  xmm1,DWORD PTR [rip+0x23661d1]        # 0x1829fb5c0
   1806953ee:	02 
   1806953ef:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   1806953f2:	ff 90 20 01 00 00    	call   QWORD PTR [rax+0x120]
   1806953f8:	48 8b 47 38          	mov    rax,QWORD PTR [rdi+0x38]
   1806953fc:	48 8b 8f 98 00 00 00 	mov    rcx,QWORD PTR [rdi+0x98]
   180695403:	48 8b 98 f8 0e 00 00 	mov    rbx,QWORD PTR [rax+0xef8]
   18069540a:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   18069540d:	48 89 5d 30          	mov    QWORD PTR [rbp+0x30],rbx
   180695411:	ff 50 48             	call   QWORD PTR [rax+0x48]
   180695414:	83 f8 01             	cmp    eax,0x1
   180695417:	74 49                	je     0x180695462
   180695419:	48 8b cb             	mov    rcx,rbx
   18069541c:	e8 bf a8 fb ff       	call   0x18064fce0
   180695421:	41 0f 28 45 00       	movaps xmm0,XMMWORD PTR [r13+0x0]
   180695426:	48 8d 4f 50          	lea    rcx,[rdi+0x50]
   18069542a:	41 0f 28 4d 10       	movaps xmm1,XMMWORD PTR [r13+0x10]
   18069542f:	4c 8d 44 24 60       	lea    r8,[rsp+0x60]
   180695434:	48 89 4d 90          	mov    QWORD PTR [rbp-0x70],rcx
   180695438:	48 8d 54 24 50       	lea    rdx,[rsp+0x50]
   18069543d:	0f 29 44 24 70       	movaps XMMWORD PTR [rsp+0x70],xmm0
   180695442:	48 8b c8             	mov    rcx,rax
   180695445:	0f 29 4d 80          	movaps XMMWORD PTR [rbp-0x80],xmm1
   180695449:	f3 44 0f 11 54 24 60 	movss  DWORD PTR [rsp+0x60],xmm10
   180695450:	89 75 98             	mov    DWORD PTR [rbp-0x68],esi
   180695453:	4c 8b 08             	mov    r9,QWORD PTR [rax]
   180695456:	41 ff 91 e0 00 00 00 	call   QWORD PTR [r9+0xe0]
   18069545d:	e9 5a 04 00 00       	jmp    0x1806958bc
   180695462:	4c 89 a4 24 00 01 00 	mov    QWORD PTR [rsp+0x100],r12
   180695469:	00 
   18069546a:	48 8d 77 50          	lea    rsi,[rdi+0x50]
   18069546e:	4c 89 b4 24 f0 00 00 	mov    QWORD PTR [rsp+0xf0],r14
   180695475:	00 
   180695476:	45 33 f6             	xor    r14d,r14d
   180695479:	0f 29 bc 24 d0 00 00 	movaps XMMWORD PTR [rsp+0xd0],xmm7
   180695480:	00 
   180695481:	0f 57 ff             	xorps  xmm7,xmm7
   180695484:	44 0f 29 84 24 c0 00 	movaps XMMWORD PTR [rsp+0xc0],xmm8
   18069548b:	00 00 
   18069548d:	f3 44 0f 10 05 8a 61 	movss  xmm8,DWORD PTR [rip+0x236618a]        # 0x1829fb620
   180695494:	36 02 
   180695496:	44 0f 29 8c 24 b0 00 	movaps XMMWORD PTR [rsp+0xb0],xmm9
   18069549d:	00 00 
   18069549f:	f3 44 0f 10 0d 98 94 	movss  xmm9,DWORD PTR [rip+0x2489498]        # 0x182b1e940
   1806954a6:	48 02 
   1806954a8:	f3 44 0f 11 54 24 44 	movss  DWORD PTR [rsp+0x44],xmm10
   1806954af:	44 89 74 24 40       	mov    DWORD PTR [rsp+0x40],r14d
   1806954b4:	44 89 74 24 48       	mov    DWORD PTR [rsp+0x48],r14d
   1806954b9:	0f 1f 80 00 00 00 00 	nop    DWORD PTR [rax+0x0]
   1806954c0:	48 8b 8f 98 00 00 00 	mov    rcx,QWORD PTR [rdi+0x98]
   1806954c7:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   1806954ca:	ff 50 48             	call   QWORD PTR [rax+0x48]
   1806954cd:	83 f8 01             	cmp    eax,0x1
   1806954d0:	0f 85 7b 01 00 00    	jne    0x180695651
   1806954d6:	f3 0f 10 44 24 44    	movss  xmm0,DWORD PTR [rsp+0x44]
   1806954dc:	48 8d 77 50          	lea    rsi,[rdi+0x50]
   1806954e0:	0f 2f c7             	comiss xmm0,xmm7
   1806954e3:	0f 86 68 01 00 00    	jbe    0x180695651
   1806954e9:	48 8d 77 50          	lea    rsi,[rdi+0x50]
   1806954ed:	48 8b ce             	mov    rcx,rsi
   1806954f0:	e8 db ae fb ff       	call   0x1806503d0
   1806954f5:	44 8b f0             	mov    r14d,eax
   1806954f8:	3b 47 70             	cmp    eax,DWORD PTR [rdi+0x70]
   1806954fb:	0f 84 93 00 00 00    	je     0x180695594
   180695501:	48 8d 0d b8 bd 5a 03 	lea    rcx,[rip+0x35abdb8]        # 0x183c412c0
   180695508:	e8 e3 a4 bd ff       	call   0x18026f9f0
   18069550d:	0f 2f c7             	comiss xmm0,xmm7
   180695510:	76 53                	jbe    0x180695565
   180695512:	48 8d 0d a7 bd 5a 03 	lea    rcx,[rip+0x35abda7]        # 0x183c412c0
   180695519:	e8 d2 a4 bd ff       	call   0x18026f9f0
   18069551e:	41 8b d6             	mov    edx,r14d
   180695521:	48 8d 4d 40          	lea    rcx,[rbp+0x40]
   180695525:	0f 28 f0             	movaps xmm6,xmm0
   180695528:	e8 83 66 08 00       	call   0x18071bbb0
   18069552d:	48 8b 4f 38          	mov    rcx,QWORD PTR [rdi+0x38]
   180695531:	48 8b d8             	mov    rbx,rax
   180695534:	e8 57 3f 7a 00       	call   0x180e39490
   180695539:	c6 44 24 38 00       	mov    BYTE PTR [rsp+0x38],0x0
   18069553e:	4c 8d 05 f3 78 35 02 	lea    r8,[rip+0x23578f3]        # 0x1829ece38
   180695545:	f3 0f 11 74 24 30    	movss  DWORD PTR [rsp+0x30],xmm6
   18069554b:	41 0f 28 d8          	movaps xmm3,xmm8
   18069554f:	c6 44 24 28 01       	mov    BYTE PTR [rsp+0x28],0x1
   180695554:	41 0f 28 c9          	movaps xmm1,xmm9
   180695558:	48 8b c8             	mov    rcx,rax
   18069555b:	48 89 5c 24 20       	mov    QWORD PTR [rsp+0x20],rbx
   180695560:	e8 fb 05 ab 01       	call   0x182145b60
   180695565:	8b 5f 70             	mov    ebx,DWORD PTR [rdi+0x70]
   180695568:	45 8b c6             	mov    r8d,r14d
   18069556b:	48 8b 4f 38          	mov    rcx,QWORD PTR [rdi+0x38]
   18069556f:	8b d3                	mov    edx,ebx
   180695571:	44 89 77 70          	mov    DWORD PTR [rdi+0x70],r14d
   180695575:	48 8b 89 f8 0e 00 00 	mov    rcx,QWORD PTR [rcx+0xef8]
   18069557c:	e8 0f 03 fd ff       	call   0x180665890
   180695581:	44 8b 47 70          	mov    r8d,DWORD PTR [rdi+0x70]
   180695585:	8b d3                	mov    edx,ebx
   180695587:	48 8b 4f 38          	mov    rcx,QWORD PTR [rdi+0x38]
   18069558b:	e8 40 7f f6 ff       	call   0x1805fd4d0
   180695590:	48 8b 5d 30          	mov    rbx,QWORD PTR [rbp+0x30]
   180695594:	48 8b cb             	mov    rcx,rbx
   180695597:	e8 44 a7 fb ff       	call   0x18064fce0
   18069559c:	f3 0f 10 44 24 44    	movss  xmm0,DWORD PTR [rsp+0x44]
   1806955a2:	4c 8d 44 24 60       	lea    r8,[rsp+0x60]
   1806955a7:	41 0f 28 4d 10       	movaps xmm1,XMMWORD PTR [r13+0x10]
   1806955ac:	48 8d 54 24 50       	lea    rdx,[rsp+0x50]
   1806955b1:	8b 4d 48             	mov    ecx,DWORD PTR [rbp+0x48]
   1806955b4:	f3 0f 11 44 24 60    	movss  DWORD PTR [rsp+0x60],xmm0
   1806955ba:	41 0f 28 45 00       	movaps xmm0,XMMWORD PTR [r13+0x0]
   1806955bf:	89 4d 98             	mov    DWORD PTR [rbp-0x68],ecx
   1806955c2:	0f 29 44 24 70       	movaps XMMWORD PTR [rsp+0x70],xmm0
   1806955c7:	48 89 75 90          	mov    QWORD PTR [rbp-0x70],rsi
   1806955cb:	0f 29 4d 80          	movaps XMMWORD PTR [rbp-0x80],xmm1
   1806955cf:	48 8b 08             	mov    rcx,QWORD PTR [rax]
   1806955d2:	4c 8b 89 e0 00 00 00 	mov    r9,QWORD PTR [rcx+0xe0]
   1806955d9:	48 8b c8             	mov    rcx,rax
   1806955dc:	41 ff d1             	call   r9
   1806955df:	f2 0f 10 00          	movsd  xmm0,QWORD PTR [rax]
   1806955e3:	f2 0f 11 44 24 40    	movsd  QWORD PTR [rsp+0x40],xmm0
   1806955e9:	f3 0f 10 44 24 60    	movss  xmm0,DWORD PTR [rsp+0x60]
   1806955ef:	0f 2e 44 24 44       	ucomiss xmm0,DWORD PTR [rsp+0x44]
   1806955f4:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
   1806955f7:	89 44 24 48          	mov    DWORD PTR [rsp+0x48],eax
   1806955fb:	7a 02                	jp     0x1806955ff
   1806955fd:	74 0d                	je     0x18069560c
   1806955ff:	83 7c 24 40 00       	cmp    DWORD PTR [rsp+0x40],0x0
   180695604:	0f 8d b6 fe ff ff    	jge    0x1806954c0
   18069560a:	eb 45                	jmp    0x180695651
   18069560c:	8b 0d 72 e3 ee 03    	mov    ecx,DWORD PTR [rip+0x3eee372]        # 0x184583984
   180695612:	ba 02 00 00 00       	mov    edx,0x2
   180695617:	ff 15 53 1d 33 02    	call   QWORD PTR [rip+0x2331d53]        # 0x1829c7370
   18069561d:	84 c0                	test   al,al
   18069561f:	74 28                	je     0x180695649
   180695621:	48 8b 4f 38          	mov    rcx,QWORD PTR [rdi+0x38]
   180695625:	48 8b 49 10          	mov    rcx,QWORD PTR [rcx+0x10]
   180695629:	e8 f2 c2 e4 01       	call   0x1824e1920
   18069562e:	8b 0d 50 e3 ee 03    	mov    ecx,DWORD PTR [rip+0x3eee350]        # 0x184583984
   180695634:	4c 8d 05 dd 75 4a 02 	lea    r8,[rip+0x24a75dd]        # 0x182b3cc18
   18069563b:	4c 8b c8             	mov    r9,rax
   18069563e:	ba 02 00 00 00       	mov    edx,0x2
   180695643:	ff 15 1f 1d 33 02    	call   QWORD PTR [rip+0x2331d1f]        # 0x1829c7368
   180695649:	c7 44 24 40 fb ff ff 	mov    DWORD PTR [rsp+0x40],0xfffffffb
   180695650:	ff 
   180695651:	48 8b 8f 98 00 00 00 	mov    rcx,QWORD PTR [rdi+0x98]
   180695658:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   18069565b:	ff 50 48             	call   QWORD PTR [rax+0x48]
   18069565e:	44 0f 28 8c 24 b0 00 	movaps xmm9,XMMWORD PTR [rsp+0xb0]
   180695665:	00 00 
   180695667:	44 0f 28 84 24 c0 00 	movaps xmm8,XMMWORD PTR [rsp+0xc0]
   18069566e:	00 00 
   180695670:	4c 8b a4 24 00 01 00 	mov    r12,QWORD PTR [rsp+0x100]
   180695677:	00 
   180695678:	83 f8 01             	cmp    eax,0x1
   18069567b:	75 12                	jne    0x18069568f
   18069567d:	48 8b ce             	mov    rcx,rsi
   180695680:	e8 4b ad fb ff       	call   0x1806503d0
   180695685:	8b d0                	mov    edx,eax
   180695687:	48 8b cf             	mov    rcx,rdi
   18069568a:	e8 01 28 00 00       	call   0x180697e90
   18069568f:	8b 44 24 40          	mov    eax,DWORD PTR [rsp+0x40]
   180695693:	83 f8 fb             	cmp    eax,0xfffffffb
   180695696:	75 18                	jne    0x1806956b0
   180695698:	ba 08 00 00 00       	mov    edx,0x8
   18069569d:	41 b8 01 00 00 00    	mov    r8d,0x1
   1806956a3:	48 8b cf             	mov    rcx,rdi
   1806956a6:	e8 f5 0b 00 00       	call   0x1806962a0
   1806956ab:	e9 bd 01 00 00       	jmp    0x18069586d
   1806956b0:	85 c0                	test   eax,eax
   1806956b2:	0f 89 69 01 00 00    	jns    0x180695821
   1806956b8:	83 f8 fd             	cmp    eax,0xfffffffd
   1806956bb:	0f 85 be 00 00 00    	jne    0x18069577f
   1806956c1:	48 8b 87 98 00 00 00 	mov    rax,QWORD PTR [rdi+0x98]
   1806956c8:	48 8b 40 10          	mov    rax,QWORD PTR [rax+0x10]
   1806956cc:	48 85 c0             	test   rax,rax
   1806956cf:	0f 84 aa 00 00 00    	je     0x18069577f
   1806956d5:	f6 40 0c 02          	test   BYTE PTR [rax+0xc],0x2
   1806956d9:	0f 84 a0 00 00 00    	je     0x18069577f
   1806956df:	8b 40 38             	mov    eax,DWORD PTR [rax+0x38]
   1806956e2:	83 f8 ff             	cmp    eax,0xffffffff
   1806956e5:	74 58                	je     0x18069573f
   1806956e7:	4c 8b 05 52 aa 36 03 	mov    r8,QWORD PTR [rip+0x336aa52]        # 0x183a00140
   1806956ee:	4d 85 c0             	test   r8,r8
   1806956f1:	74 4c                	je     0x18069573f
   1806956f3:	83 f8 fe             	cmp    eax,0xfffffffe
   1806956f6:	74 37                	je     0x18069572f
   1806956f8:	8b d0                	mov    edx,eax
   1806956fa:	81 e2 ff 7f 00 00    	and    edx,0x7fff
   180695700:	8b ca                	mov    ecx,edx
   180695702:	48 c1 e9 09          	shr    rcx,0x9
   180695706:	4d 8b 0c c8          	mov    r9,QWORD PTR [r8+rcx*8]
   18069570a:	4d 85 c9             	test   r9,r9
   18069570d:	74 20                	je     0x18069572f
   18069570f:	8b ca                	mov    ecx,edx
   180695711:	81 e1 ff 01 00 00    	and    ecx,0x1ff
   180695717:	48 6b d1 70          	imul   rdx,rcx,0x70
   18069571b:	49 03 d1             	add    rdx,r9
   18069571e:	74 0f                	je     0x18069572f
   180695720:	39 42 10             	cmp    DWORD PTR [rdx+0x10],eax
   180695723:	41 be 00 00 00 00    	mov    r14d,0x0
   180695729:	49 0f 45 d6          	cmovne rdx,r14
   18069572d:	eb 06                	jmp    0x180695735
   18069572f:	45 33 f6             	xor    r14d,r14d
   180695732:	41 8b d6             	mov    edx,r14d
   180695735:	48 85 d2             	test   rdx,rdx
   180695738:	74 08                	je     0x180695742
   18069573a:	48 8b 0a             	mov    rcx,QWORD PTR [rdx]
   18069573d:	eb 06                	jmp    0x180695745
   18069573f:	45 33 f6             	xor    r14d,r14d
   180695742:	49 8b ce             	mov    rcx,r14
   180695745:	4c 8d 0d e4 2c 26 03 	lea    r9,[rip+0x3262ce4]        # 0x1838f8430
   18069574c:	44 89 74 24 20       	mov    DWORD PTR [rsp+0x20],r14d
   180695751:	4c 8d 05 88 bf 25 03 	lea    r8,[rip+0x325bf88]        # 0x1838f16e0
   180695758:	33 d2                	xor    edx,edx
   18069575a:	e8 61 d4 25 02       	call   0x1828f2bc0
   18069575f:	48 85 c0             	test   rax,rax
   180695762:	74 1e                	je     0x180695782
   180695764:	48 8b 4f 38          	mov    rcx,QWORD PTR [rdi+0x38]
   180695768:	48 8b d0             	mov    rdx,rax
   18069576b:	4c 8b 01             	mov    r8,QWORD PTR [rcx]
   18069576e:	41 ff 90 18 0f 00 00 	call   QWORD PTR [r8+0xf18]
   180695775:	44 89 74 24 40       	mov    DWORD PTR [rsp+0x40],r14d
   18069577a:	e9 ee 00 00 00       	jmp    0x18069586d
   18069577f:	45 33 f6             	xor    r14d,r14d
   180695782:	48 8b 4f 38          	mov    rcx,QWORD PTR [rdi+0x38]
   180695786:	48 8d 54 24 40       	lea    rdx,[rsp+0x40]
   18069578b:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   18069578e:	ff 90 c8 0c 00 00    	call   QWORD PTR [rax+0xcc8]
   180695794:	84 c0                	test   al,al
   180695796:	75 40                	jne    0x1806957d8
   180695798:	48 8b 05 a9 bb 5a 03 	mov    rax,QWORD PTR [rip+0x35abba9]        # 0x183c41348
   18069579f:	80 78 58 00          	cmp    BYTE PTR [rax+0x58],0x0
   1806957a3:	74 16                	je     0x1806957bb
   1806957a5:	48 8b 57 38          	mov    rdx,QWORD PTR [rdi+0x38]
   1806957a9:	4c 8d 05 28 74 4a 02 	lea    r8,[rip+0x24a7428]        # 0x182b3cbd8
   1806957b0:	8b 0d ce e1 ee 03    	mov    ecx,DWORD PTR [rip+0x3eee1ce]        # 0x184583984
   1806957b6:	e8 75 a0 f9 ff       	call   0x18062f830
   1806957bb:	41 b0 01             	mov    r8b,0x1
   1806957be:	48 8b cf             	mov    rcx,rdi
   1806957c1:	41 0f b6 d0          	movzx  edx,r8b
   1806957c5:	e8 56 21 ff ff       	call   0x180687920
   1806957ca:	84 c0                	test   al,al
   1806957cc:	74 0a                	je     0x1806957d8
   1806957ce:	44 89 74 24 40       	mov    DWORD PTR [rsp+0x40],r14d
   1806957d3:	e9 95 00 00 00       	jmp    0x18069586d
   1806957d8:	8b 54 24 40          	mov    edx,DWORD PTR [rsp+0x40]
   1806957dc:	85 d2                	test   edx,edx
   1806957de:	0f 89 89 00 00 00    	jns    0x18069586d
   1806957e4:	48 8b 07             	mov    rax,QWORD PTR [rdi]
   1806957e7:	48 8b cf             	mov    rcx,rdi
   1806957ea:	ff 90 b0 00 00 00    	call   QWORD PTR [rax+0xb0]
   1806957f0:	84 c0                	test   al,al
   1806957f2:	75 79                	jne    0x18069586d
   1806957f4:	f3 0f 10 44 24 44    	movss  xmm0,DWORD PTR [rsp+0x44]
   1806957fa:	41 0f 2e c2          	ucomiss xmm0,xmm10
   1806957fe:	7a 06                	jp     0x180695806
   180695800:	75 04                	jne    0x180695806
   180695802:	b2 01                	mov    dl,0x1
   180695804:	eb 02                	jmp    0x180695808
   180695806:	32 d2                	xor    dl,dl
   180695808:	8b 4c 24 40          	mov    ecx,DWORD PTR [rsp+0x40]
   18069580c:	e8 0f 04 00 00       	call   0x180695c20
   180695811:	0f b7 d0             	movzx  edx,ax
   180695814:	45 33 c0             	xor    r8d,r8d
   180695817:	48 8b cf             	mov    rcx,rdi
   18069581a:	e8 81 0a 00 00       	call   0x1806962a0
   18069581f:	eb 4c                	jmp    0x18069586d
   180695821:	48 8b 8f 98 00 00 00 	mov    rcx,QWORD PTR [rdi+0x98]
   180695828:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   18069582b:	ff 50 40             	call   QWORD PTR [rax+0x40]
   18069582e:	83 f8 01             	cmp    eax,0x1
   180695831:	75 3a                	jne    0x18069586d
   180695833:	f3 0f 10 44 24 48    	movss  xmm0,DWORD PTR [rsp+0x48]
   180695839:	0f 2e c7             	ucomiss xmm0,xmm7
   18069583c:	7a 2f                	jp     0x18069586d
   18069583e:	75 2d                	jne    0x18069586d
   180695840:	48 8b 8f 98 00 00 00 	mov    rcx,QWORD PTR [rdi+0x98]
   180695847:	e8 f4 4f 03 00       	call   0x1806ca840
   18069584c:	48 8b 8f 98 00 00 00 	mov    rcx,QWORD PTR [rdi+0x98]
   180695853:	0f 28 f0             	movaps xmm6,xmm0
   180695856:	e8 25 71 03 00       	call   0x1806cc980
   18069585b:	0f 2f f0             	comiss xmm6,xmm0
   18069585e:	76 0d                	jbe    0x18069586d
   180695860:	45 33 c0             	xor    r8d,r8d
   180695863:	b2 01                	mov    dl,0x1
   180695865:	48 8b cf             	mov    rcx,rdi
   180695868:	e8 b3 20 ff ff       	call   0x180687920
   18069586d:	48 8b 8f 98 00 00 00 	mov    rcx,QWORD PTR [rdi+0x98]
   180695874:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   180695877:	ff 50 48             	call   QWORD PTR [rax+0x48]
   18069587a:	0f 28 bc 24 d0 00 00 	movaps xmm7,XMMWORD PTR [rsp+0xd0]
   180695881:	00 
   180695882:	4c 8b b4 24 f0 00 00 	mov    r14,QWORD PTR [rsp+0xf0]
   180695889:	00 
   18069588a:	83 f8 01             	cmp    eax,0x1
   18069588d:	74 2d                	je     0x1806958bc
   18069588f:	48 8b 47 48          	mov    rax,QWORD PTR [rdi+0x48]
   180695893:	48 8d 4f 48          	lea    rcx,[rdi+0x48]
   180695897:	ff 50 18             	call   QWORD PTR [rax+0x18]
   18069589a:	a9 f9 ff ff ff       	test   eax,0xfffffff9
   18069589f:	75 05                	jne    0x1806958a6
   1806958a1:	83 f8 04             	cmp    eax,0x4
   1806958a4:	75 16                	jne    0x1806958bc
   1806958a6:	ba ff ff ff ff       	mov    edx,0xffffffff
   1806958ab:	48 8b cf             	mov    rcx,rdi
   1806958ae:	e8 dd 25 00 00       	call   0x180697e90
   1806958b3:	48 8b 4f 38          	mov    rcx,QWORD PTR [rdi+0x38]
   1806958b7:	e8 64 7e f8 ff       	call   0x18061d720
   1806958bc:	44 0f 28 94 24 a0 00 	movaps xmm10,XMMWORD PTR [rsp+0xa0]
   1806958c3:	00 00 
   1806958c5:	0f 28 b4 24 e0 00 00 	movaps xmm6,XMMWORD PTR [rsp+0xe0]
   1806958cc:	00 
   1806958cd:	4c 8b ac 24 f8 00 00 	mov    r13,QWORD PTR [rsp+0xf8]
   1806958d4:	00 
   1806958d5:	48 8b bc 24 08 01 00 	mov    rdi,QWORD PTR [rsp+0x108]
   1806958dc:	00 
   1806958dd:	48 8b b4 24 10 01 00 	mov    rsi,QWORD PTR [rsp+0x110]
   1806958e4:	00 
   1806958e5:	48 8b 9c 24 38 01 00 	mov    rbx,QWORD PTR [rsp+0x138]
   1806958ec:	00 
   1806958ed:	4d 85 ff             	test   r15,r15
   1806958f0:	74 09                	je     0x1806958fb
   1806958f2:	49 8b 07             	mov    rax,QWORD PTR [r15]
   1806958f5:	49 8b cf             	mov    rcx,r15
   1806958f8:	ff 50 08             	call   QWORD PTR [rax+0x8]
   1806958fb:	48 81 c4 18 01 00 00 	add    rsp,0x118
   180695902:	41 5f                	pop    r15
   180695904:	5d                   	pop    rbp
   180695905:	c3                   	ret
