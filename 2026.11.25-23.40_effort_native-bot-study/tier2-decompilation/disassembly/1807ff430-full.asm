
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

00000001807ff430 <.text+0x7fe430>:
   1807ff430:	48 8b c4             	mov    rax,rsp
   1807ff433:	89 50 10             	mov    DWORD PTR [rax+0x10],edx
   1807ff436:	48 89 48 08          	mov    QWORD PTR [rax+0x8],rcx
   1807ff43a:	55                   	push   rbp
   1807ff43b:	53                   	push   rbx
   1807ff43c:	56                   	push   rsi
   1807ff43d:	57                   	push   rdi
   1807ff43e:	41 54                	push   r12
   1807ff440:	41 55                	push   r13
   1807ff442:	41 56                	push   r14
   1807ff444:	41 57                	push   r15
   1807ff446:	48 8d 68 a1          	lea    rbp,[rax-0x5f]
   1807ff44a:	48 81 ec a8 00 00 00 	sub    rsp,0xa8
   1807ff451:	0f 29 70 a8          	movaps XMMWORD PTR [rax-0x58],xmm6
   1807ff455:	8b fa                	mov    edi,edx
   1807ff457:	0f 29 78 98          	movaps XMMWORD PTR [rax-0x68],xmm7
   1807ff45b:	44 0f 29 54 24 50    	movaps XMMWORD PTR [rsp+0x50],xmm10
   1807ff461:	45 0f 57 d2          	xorps  xmm10,xmm10
   1807ff465:	83 fa ff             	cmp    edx,0xffffffff
   1807ff468:	0f 84 06 09 00 00    	je     0x1807ffd74
   1807ff46e:	48 8b 15 db ca 1c 03 	mov    rdx,QWORD PTR [rip+0x31ccadb]        # 0x1839cbf50
   1807ff475:	48 85 d2             	test   rdx,rdx
   1807ff478:	0f 84 f6 08 00 00    	je     0x1807ffd74
   1807ff47e:	83 ff fe             	cmp    edi,0xfffffffe
   1807ff481:	74 33                	je     0x1807ff4b6
   1807ff483:	8b cf                	mov    ecx,edi
   1807ff485:	81 e1 ff 7f 00 00    	and    ecx,0x7fff
   1807ff48b:	8b c1                	mov    eax,ecx
   1807ff48d:	48 c1 e8 09          	shr    rax,0x9
   1807ff491:	4c 8b 04 c2          	mov    r8,QWORD PTR [rdx+rax*8]
   1807ff495:	4d 85 c0             	test   r8,r8
   1807ff498:	74 1c                	je     0x1807ff4b6
   1807ff49a:	8b c1                	mov    eax,ecx
   1807ff49c:	25 ff 01 00 00       	and    eax,0x1ff
   1807ff4a1:	48 6b d8 70          	imul   rbx,rax,0x70
   1807ff4a5:	49 03 d8             	add    rbx,r8
   1807ff4a8:	74 0c                	je     0x1807ff4b6
   1807ff4aa:	45 33 f6             	xor    r14d,r14d
   1807ff4ad:	39 7b 10             	cmp    DWORD PTR [rbx+0x10],edi
   1807ff4b0:	49 0f 45 de          	cmovne rbx,r14
   1807ff4b4:	eb 06                	jmp    0x1807ff4bc
   1807ff4b6:	45 33 f6             	xor    r14d,r14d
   1807ff4b9:	41 8b de             	mov    ebx,r14d
   1807ff4bc:	48 85 db             	test   rbx,rbx
   1807ff4bf:	0f 84 af 08 00 00    	je     0x1807ffd74
   1807ff4c5:	48 8b 1b             	mov    rbx,QWORD PTR [rbx]
   1807ff4c8:	48 85 db             	test   rbx,rbx
   1807ff4cb:	0f 84 a3 08 00 00    	je     0x1807ffd74
   1807ff4d1:	48 8b 03             	mov    rax,QWORD PTR [rbx]
   1807ff4d4:	48 8b cb             	mov    rcx,rbx
   1807ff4d7:	ff 90 30 05 00 00    	call   QWORD PTR [rax+0x530]
   1807ff4dd:	84 c0                	test   al,al
   1807ff4df:	0f 84 8f 08 00 00    	je     0x1807ffd74
   1807ff4e5:	48 8b 03             	mov    rax,QWORD PTR [rbx]
   1807ff4e8:	48 8b cb             	mov    rcx,rbx
   1807ff4eb:	ff 90 38 05 00 00    	call   QWORD PTR [rax+0x538]
   1807ff4f1:	48 8b f3             	mov    rsi,rbx
   1807ff4f4:	84 c0                	test   al,al
   1807ff4f6:	74 13                	je     0x1807ff50b
   1807ff4f8:	48 8b 03             	mov    rax,QWORD PTR [rbx]
   1807ff4fb:	48 8b cb             	mov    rcx,rbx
   1807ff4fe:	ff 90 d8 0c 00 00    	call   QWORD PTR [rax+0xcd8]
   1807ff504:	84 c0                	test   al,al
   1807ff506:	75 03                	jne    0x1807ff50b
   1807ff508:	4c 8b f3             	mov    r14,rbx
   1807ff50b:	48 8b 06             	mov    rax,QWORD PTR [rsi]
   1807ff50e:	48 8b ce             	mov    rcx,rsi
   1807ff511:	ff 90 08 02 00 00    	call   QWORD PTR [rax+0x208]
   1807ff517:	83 f8 01             	cmp    eax,0x1
   1807ff51a:	75 1a                	jne    0x1807ff536
   1807ff51c:	4d 85 f6             	test   r14,r14
   1807ff51f:	74 15                	je     0x1807ff536
   1807ff521:	44 0f b6 f8          	movzx  r15d,al
   1807ff525:	48 8b cb             	mov    rcx,rbx
   1807ff528:	48 8b 03             	mov    rax,QWORD PTR [rbx]
   1807ff52b:	ff 90 08 02 00 00    	call   QWORD PTR [rax+0x208]
   1807ff531:	44 8b e8             	mov    r13d,eax
   1807ff534:	eb 17                	jmp    0x1807ff54d
   1807ff536:	48 8b 06             	mov    rax,QWORD PTR [rsi]
   1807ff539:	48 8b ce             	mov    rcx,rsi
   1807ff53c:	ff 90 08 02 00 00    	call   QWORD PTR [rax+0x208]
   1807ff542:	45 32 ff             	xor    r15b,r15b
   1807ff545:	44 8b e8             	mov    r13d,eax
   1807ff548:	4d 85 f6             	test   r14,r14
   1807ff54b:	74 15                	je     0x1807ff562
   1807ff54d:	49 8b 06             	mov    rax,QWORD PTR [r14]
   1807ff550:	49 8b ce             	mov    rcx,r14
   1807ff553:	ff 90 80 0c 00 00    	call   QWORD PTR [rax+0xc80]
   1807ff559:	84 c0                	test   al,al
   1807ff55b:	75 05                	jne    0x1807ff562
   1807ff55d:	41 b4 01             	mov    r12b,0x1
   1807ff560:	eb 03                	jmp    0x1807ff565
   1807ff562:	45 32 e4             	xor    r12b,r12b
   1807ff565:	48 8b 5d 67          	mov    rbx,QWORD PTR [rbp+0x67]
   1807ff569:	48 8b ce             	mov    rcx,rsi
   1807ff56c:	48 8b 9b 98 4b 00 00 	mov    rbx,QWORD PTR [rbx+0x4b98]
   1807ff573:	e8 58 4f 55 01       	call   0x181d544d0
   1807ff578:	f3 0f 10 43 1c       	movss  xmm0,DWORD PTR [rbx+0x1c]
   1807ff57d:	48 8b 5d 67          	mov    rbx,QWORD PTR [rbp+0x67]
   1807ff581:	66 0f 6e c8          	movd   xmm1,eax
   1807ff585:	0f 5b c9             	cvtdq2ps xmm1,xmm1
   1807ff588:	48 8b 83 98 4b 00 00 	mov    rax,QWORD PTR [rbx+0x4b98]
   1807ff58f:	0f 2f c1             	comiss xmm0,xmm1
   1807ff592:	0f 93 c1             	setae  cl
   1807ff595:	88 4d 77             	mov    BYTE PTR [rbp+0x77],cl
   1807ff598:	84 c9                	test   cl,cl
   1807ff59a:	74 07                	je     0x1807ff5a3
   1807ff59c:	f3 0f 10 40 20       	movss  xmm0,DWORD PTR [rax+0x20]
   1807ff5a1:	eb 03                	jmp    0x1807ff5a6
   1807ff5a3:	0f 57 c0             	xorps  xmm0,xmm0
   1807ff5a6:	45 84 ff             	test   r15b,r15b
   1807ff5a9:	74 07                	je     0x1807ff5b2
   1807ff5ab:	f3 0f 10 70 24       	movss  xmm6,DWORD PTR [rax+0x24]
   1807ff5b0:	eb 03                	jmp    0x1807ff5b5
   1807ff5b2:	0f 57 f6             	xorps  xmm6,xmm6
   1807ff5b5:	f3 0f 59 70 28       	mulss  xmm6,DWORD PTR [rax+0x28]
   1807ff5ba:	48 8d 55 97          	lea    rdx,[rbp-0x69]
   1807ff5be:	48 8b 4b 18          	mov    rcx,QWORD PTR [rbx+0x18]
   1807ff5c2:	f3 0f 59 f0          	mulss  xmm6,xmm0
   1807ff5c6:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   1807ff5c9:	f3 0f 59 f6          	mulss  xmm6,xmm6
   1807ff5cd:	ff 90 c8 05 00 00    	call   QWORD PTR [rax+0x5c8]
   1807ff5d3:	48 8b 06             	mov    rax,QWORD PTR [rsi]
   1807ff5d6:	48 8d 55 a3          	lea    rdx,[rbp-0x5d]
   1807ff5da:	48 8b ce             	mov    rcx,rsi
   1807ff5dd:	ff 90 c8 05 00 00    	call   QWORD PTR [rax+0x5c8]
   1807ff5e3:	f3 0f 10 55 97       	movss  xmm2,DWORD PTR [rbp-0x69]
   1807ff5e8:	f3 0f 10 7d 9b       	movss  xmm7,DWORD PTR [rbp-0x65]
   1807ff5ed:	f2 0f 10 08          	movsd  xmm1,QWORD PTR [rax]
   1807ff5f1:	0f 28 c1             	movaps xmm0,xmm1
   1807ff5f4:	f3 0f 5c d1          	subss  xmm2,xmm1
   1807ff5f8:	f3 0f 10 4d 9f       	movss  xmm1,DWORD PTR [rbp-0x61]
   1807ff5fd:	f3 0f 5c 48 08       	subss  xmm1,DWORD PTR [rax+0x8]
   1807ff602:	0f c6 c0 55          	shufps xmm0,xmm0,0x55
   1807ff606:	f3 0f 5c f8          	subss  xmm7,xmm0
   1807ff60a:	f3 0f 59 d2          	mulss  xmm2,xmm2
   1807ff60e:	f3 0f 59 c9          	mulss  xmm1,xmm1
   1807ff612:	f3 0f 59 ff          	mulss  xmm7,xmm7
   1807ff616:	f3 0f 58 fa          	addss  xmm7,xmm2
   1807ff61a:	f3 0f 58 f9          	addss  xmm7,xmm1
   1807ff61e:	0f 2f fe             	comiss xmm7,xmm6
   1807ff621:	0f 87 4d 07 00 00    	ja     0x1807ffd74
   1807ff627:	45 84 ff             	test   r15b,r15b
   1807ff62a:	74 13                	je     0x1807ff63f
   1807ff62c:	4d 85 f6             	test   r14,r14
   1807ff62f:	74 0e                	je     0x1807ff63f
   1807ff631:	41 80 be c4 0e 00 00 	cmp    BYTE PTR [r14+0xec4],0x0
   1807ff638:	00 
   1807ff639:	0f 85 35 07 00 00    	jne    0x1807ffd74
   1807ff63f:	ba 28 00 00 00       	mov    edx,0x28
   1807ff644:	48 8b ce             	mov    rcx,rsi
   1807ff647:	e8 a4 0c 62 00       	call   0x180e202f0
   1807ff64c:	84 c0                	test   al,al
   1807ff64e:	0f 85 20 07 00 00    	jne    0x1807ffd74
   1807ff654:	ba 29 00 00 00       	mov    edx,0x29
   1807ff659:	48 8b ce             	mov    rcx,rsi
   1807ff65c:	e8 8f 0c 62 00       	call   0x180e202f0
   1807ff661:	84 c0                	test   al,al
   1807ff663:	0f 85 0b 07 00 00    	jne    0x1807ffd74

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

00000001807ff669 <.text+0x7fe669>:
   1807ff669:	44 0f 29 44 24 70    	movaps XMMWORD PTR [rsp+0x70],xmm8

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

00000001807ff66f <.text+0x7fe66f>:
   1807ff66f:	44 0f 29 4c 24 60    	movaps XMMWORD PTR [rsp+0x60],xmm9
   1807ff675:	f3 44 0f 10 0d 02 7d 	movss  xmm9,DWORD PTR [rip+0x21d7d02]        # 0x1829d7380
   1807ff67c:	1d 02 
   1807ff67e:	45 84 ff             	test   r15b,r15b
   1807ff681:	74 15                	je     0x1807ff698
   1807ff683:	48 8b 83 98 4b 00 00 	mov    rax,QWORD PTR [rbx+0x4b98]
   1807ff68a:	f3 0f 10 40 14       	movss  xmm0,DWORD PTR [rax+0x14]
   1807ff68f:	f3 41 0f 59 c1       	mulss  xmm0,xmm9
   1807ff694:	44 0f 28 c8          	movaps xmm9,xmm0
   1807ff698:	45 84 e4             	test   r12b,r12b
   1807ff69b:	4c 8b 65 67          	mov    r12,QWORD PTR [rbp+0x67]
   1807ff69f:	74 0e                	je     0x1807ff6af
   1807ff6a1:	49 8b 84 24 98 4b 00 	mov    rax,QWORD PTR [r12+0x4b98]
   1807ff6a8:	00 
   1807ff6a9:	f3 44 0f 59 48 18    	mulss  xmm9,DWORD PTR [rax+0x18]
   1807ff6af:	49 8b 44 24 18       	mov    rax,QWORD PTR [r12+0x18]
   1807ff6b4:	48 8d 0d 35 34 46 03 	lea    rcx,[rip+0x3463435]        # 0x183c62af0
   1807ff6bb:	41 8b 94 24 90 49 00 	mov    edx,DWORD PTR [r12+0x4990]
   1807ff6c2:	00 
   1807ff6c3:	0f b6 98 48 03 00 00 	movzx  ebx,BYTE PTR [rax+0x348]
   1807ff6ca:	44 8b c3             	mov    r8d,ebx
   1807ff6cd:	e8 2e ec fd ff       	call   0x1807de300
   1807ff6d2:	8b cb                	mov    ecx,ebx
   1807ff6d4:	44 0f b6 f0          	movzx  r14d,al
   1807ff6d8:	e8 c3 6a 43 00       	call   0x180c361a0
   1807ff6dd:	41 8b 94 24 90 49 00 	mov    edx,DWORD PTR [r12+0x4990]
   1807ff6e4:	00 
   1807ff6e5:	48 8d 0d 04 34 46 03 	lea    rcx,[rip+0x3463404]        # 0x183c62af0
   1807ff6ec:	44 8b c0             	mov    r8d,eax
   1807ff6ef:	e8 0c ec fd ff       	call   0x1807de300
   1807ff6f4:	80 7d 77 00          	cmp    BYTE PTR [rbp+0x77],0x0
   1807ff6f8:	0f b6 d8             	movzx  ebx,al
   1807ff6fb:	f3 0f 5e fe          	divss  xmm7,xmm6
   1807ff6ff:	f3 0f 10 35 4d 7c 1d 	movss  xmm6,DWORD PTR [rip+0x21d7c4d]        # 0x1829d7354
   1807ff706:	02 
   1807ff707:	44 0f 28 c6          	movaps xmm8,xmm6
   1807ff70b:	f3 44 0f 5c c7       	subss  xmm8,xmm7
   1807ff710:	f3 45 0f 59 c1       	mulss  xmm8,xmm9
   1807ff715:	f3 45 0f 58 c1       	addss  xmm8,xmm9
   1807ff71a:	74 0e                	je     0x1807ff72a
   1807ff71c:	41 0f 28 c1          	movaps xmm0,xmm9
   1807ff720:	f3 0f 59 05 08 7c 1d 	mulss  xmm0,DWORD PTR [rip+0x21d7c08]        # 0x1829d7330
   1807ff727:	02 
   1807ff728:	eb 03                	jmp    0x1807ff72d
   1807ff72a:	0f 57 c0             	xorps  xmm0,xmm0
   1807ff72d:	45 33 c0             	xor    r8d,r8d
   1807ff730:	f3 44 0f 58 c0       	addss  xmm8,xmm0
   1807ff735:	ba 04 00 00 00       	mov    edx,0x4
   1807ff73a:	49 8b cc             	mov    rcx,r12
   1807ff73d:	e8 fe 3d 00 00       	call   0x180803540
   1807ff742:	0f 2f 05 3f 7c 1d 02 	comiss xmm0,DWORD PTR [rip+0x21d7c3f]        # 0x1829d7388
   1807ff749:	76 0b                	jbe    0x1807ff756
   1807ff74b:	41 83 fd 04          	cmp    r13d,0x4
   1807ff74f:	75 05                	jne    0x1807ff756
   1807ff751:	f3 45 0f 58 c1       	addss  xmm8,xmm9
   1807ff756:	45 84 f6             	test   r14b,r14b
   1807ff759:	74 0a                	je     0x1807ff765
   1807ff75b:	45 84 ff             	test   r15b,r15b
   1807ff75e:	75 05                	jne    0x1807ff765
   1807ff760:	f3 45 0f 58 c1       	addss  xmm8,xmm9
   1807ff765:	84 db                	test   bl,bl
   1807ff767:	74 0a                	je     0x1807ff773
   1807ff769:	45 84 ff             	test   r15b,r15b
   1807ff76c:	74 05                	je     0x1807ff773
   1807ff76e:	f3 45 0f 58 c1       	addss  xmm8,xmm9
   1807ff773:	49 8b 5c 24 18       	mov    rbx,QWORD PTR [r12+0x18]
   1807ff778:	f3 0f 10 3d 14 7c 1d 	movss  xmm7,DWORD PTR [rip+0x21d7c14]        # 0x1829d7394
   1807ff77f:	02 
   1807ff780:	48 81 c3 e0 10 00 00 	add    rbx,0x10e0
   1807ff787:	74 2b                	je     0x1807ff7b4
   1807ff789:	48 8b cb             	mov    rcx,rbx
   1807ff78c:	e8 4f 7f d5 ff       	call   0x1805576e0
   1807ff791:	84 c0                	test   al,al
   1807ff793:	75 0d                	jne    0x1807ff7a2
   1807ff795:	48 8b cb             	mov    rcx,rbx
   1807ff798:	e8 53 64 d4 ff       	call   0x180545bf0
   1807ff79d:	48 85 c0             	test   rax,rax
   1807ff7a0:	74 12                	je     0x1807ff7b4
   1807ff7a2:	45 84 ff             	test   r15b,r15b
   1807ff7a5:	74 0d                	je     0x1807ff7b4
   1807ff7a7:	41 0f 28 c1          	movaps xmm0,xmm9
   1807ff7ab:	f3 0f 59 c7          	mulss  xmm0,xmm7
   1807ff7af:	f3 44 0f 58 c0       	addss  xmm8,xmm0
   1807ff7b4:	48 8b 06             	mov    rax,QWORD PTR [rsi]
   1807ff7b7:	48 8b ce             	mov    rcx,rsi
   1807ff7ba:	ff 90 08 02 00 00    	call   QWORD PTR [rax+0x208]
   1807ff7c0:	83 f8 15             	cmp    eax,0x15
   1807ff7c3:	75 05                	jne    0x1807ff7ca
   1807ff7c5:	f3 45 0f 58 c1       	addss  xmm8,xmm9
   1807ff7ca:	48 8d 55 6f          	lea    rdx,[rbp+0x6f]
   1807ff7ce:	49 8d 8c 24 a8 49 00 	lea    rcx,[r12+0x49a8]
   1807ff7d5:	00 
   1807ff7d6:	e8 85 94 ff ff       	call   0x1807f8c60
   1807ff7db:	48 63 c8             	movsxd rcx,eax
   1807ff7de:	85 c0                	test   eax,eax
   1807ff7e0:	0f 88 87 00 00 00    	js     0x1807ff86d
   1807ff7e6:	41 3b 8c 24 d0 49 00 	cmp    ecx,DWORD PTR [r12+0x49d0]
   1807ff7ed:	00 
   1807ff7ee:	7d 7d                	jge    0x1807ff86d
   1807ff7f0:	41 f7 84 24 d4 49 00 	test   DWORD PTR [r12+0x49d4],0x7fffffff
   1807ff7f7:	00 ff ff ff 7f 
   1807ff7fc:	75 05                	jne    0x1807ff803
   1807ff7fe:	45 33 c0             	xor    r8d,r8d
   1807ff801:	eb 08                	jmp    0x1807ff80b
   1807ff803:	4d 8b 84 24 d8 49 00 	mov    r8,QWORD PTR [r12+0x49d8]
   1807ff80a:	00 
   1807ff80b:	48 8d 14 49          	lea    rdx,[rcx+rcx*2]
   1807ff80f:	41 83 7c 90 08 ff    	cmp    DWORD PTR [r8+rdx*4+0x8],0xffffffff
   1807ff815:	7c 56                	jl     0x1807ff86d
   1807ff817:	8b d1                	mov    edx,ecx
   1807ff819:	49 8d 8c 24 a8 49 00 	lea    rcx,[r12+0x49a8]
   1807ff820:	00 
   1807ff821:	e8 3a f6 fe ff       	call   0x1807eee60
   1807ff826:	49 8b 4c 24 18       	mov    rcx,QWORD PTR [r12+0x18]
   1807ff82b:	48 8b d8             	mov    rbx,rax
   1807ff82e:	48 8b 51 10          	mov    rdx,QWORD PTR [rcx+0x10]
   1807ff832:	48 8d 4d 6f          	lea    rcx,[rbp+0x6f]
   1807ff836:	8b 52 38             	mov    edx,DWORD PTR [rdx+0x38]
   1807ff839:	e8 e2 ea 20 00       	call   0x180a0e320
   1807ff83e:	f3 0f 10 45 6f       	movss  xmm0,DWORD PTR [rbp+0x6f]
   1807ff843:	49 8b 8c 24 98 4b 00 	mov    rcx,QWORD PTR [r12+0x4b98]
   1807ff84a:	00 
   1807ff84b:	f3 0f 5c 03          	subss  xmm0,DWORD PTR [rbx]
   1807ff84f:	f3 0f 10 89 88 00 00 	movss  xmm1,DWORD PTR [rcx+0x88]
   1807ff856:	00 
   1807ff857:	f3 0f 5e c1          	divss  xmm0,xmm1
   1807ff85b:	f3 0f 5c f0          	subss  xmm6,xmm0
   1807ff85f:	f3 41 0f 5f f2       	maxss  xmm6,xmm10
   1807ff864:	f3 0f 5d f1          	minss  xmm6,xmm1
   1807ff868:	f3 44 0f 58 c6       	addss  xmm8,xmm6
   1807ff86d:	41 bd ff 00 00 00    	mov    r13d,0xff
   1807ff873:	45 84 ff             	test   r15b,r15b
   1807ff876:	0f 84 89 01 00 00    	je     0x1807ffa05
   1807ff87c:	49 8b 44 24 18       	mov    rax,QWORD PTR [r12+0x18]
   1807ff881:	48 8d 55 77          	lea    rdx,[rbp+0x77]
   1807ff885:	0f b6 88 48 03 00 00 	movzx  ecx,BYTE PTR [rax+0x348]
   1807ff88c:	89 4d 6f             	mov    DWORD PTR [rbp+0x6f],ecx
   1807ff88f:	48 8d 4d 6f          	lea    rcx,[rbp+0x6f]
   1807ff893:	e8 28 87 05 00       	call   0x180857fc0
   1807ff898:	48 8d 55 7f          	lea    rdx,[rbp+0x7f]
   1807ff89c:	48 8d 4d 6f          	lea    rcx,[rbp+0x6f]
   1807ff8a0:	e8 5b c1 05 00       	call   0x18085ba00
   1807ff8a5:	8b 4d 77             	mov    ecx,DWORD PTR [rbp+0x77]
   1807ff8a8:	0f 1f 84 00 00 00 00 	nop    DWORD PTR [rax+rax*1+0x0]
   1807ff8af:	00 
   1807ff8b0:	3b 4d 7f             	cmp    ecx,DWORD PTR [rbp+0x7f]
   1807ff8b3:	0f 84 4c 01 00 00    	je     0x1807ffa05
   1807ff8b9:	e8 22 ba 51 01       	call   0x181d1b2e0
   1807ff8be:	48 85 c0             	test   rax,rax
   1807ff8c1:	0f 84 c0 00 00 00    	je     0x1807ff987
   1807ff8c7:	48 8b c8             	mov    rcx,rax
   1807ff8ca:	e8 81 3d 33 00       	call   0x180b33650
   1807ff8cf:	48 8b d8             	mov    rbx,rax
   1807ff8d2:	48 85 c0             	test   rax,rax
   1807ff8d5:	0f 84 ac 00 00 00    	je     0x1807ff987
   1807ff8db:	48 8b 10             	mov    rdx,QWORD PTR [rax]
   1807ff8de:	48 8b c8             	mov    rcx,rax
   1807ff8e1:	ff 92 38 05 00 00    	call   QWORD PTR [rdx+0x538]
   1807ff8e7:	84 c0                	test   al,al
   1807ff8e9:	0f 84 98 00 00 00    	je     0x1807ff987
   1807ff8ef:	48 8b 03             	mov    rax,QWORD PTR [rbx]
   1807ff8f2:	48 8b cb             	mov    rcx,rbx
   1807ff8f5:	ff 90 d8 0c 00 00    	call   QWORD PTR [rax+0xcd8]
   1807ff8fb:	84 c0                	test   al,al
   1807ff8fd:	0f 85 84 00 00 00    	jne    0x1807ff987
   1807ff903:	48 8b 03             	mov    rax,QWORD PTR [rbx]
   1807ff906:	48 8b cb             	mov    rcx,rbx
   1807ff909:	ff 90 80 0c 00 00    	call   QWORD PTR [rax+0xc80]
   1807ff90f:	84 c0                	test   al,al
   1807ff911:	74 74                	je     0x1807ff987
   1807ff913:	48 8b b3 00 1f 00 00 	mov    rsi,QWORD PTR [rbx+0x1f00]
   1807ff91a:	48 85 f6             	test   rsi,rsi
   1807ff91d:	74 68                	je     0x1807ff987
   1807ff91f:	49 3b f4             	cmp    rsi,r12
   1807ff922:	74 63                	je     0x1807ff987
   1807ff924:	48 8b 03             	mov    rax,QWORD PTR [rbx]
   1807ff927:	48 8b cb             	mov    rcx,rbx
   1807ff92a:	ff 90 30 05 00 00    	call   QWORD PTR [rax+0x530]
   1807ff930:	84 c0                	test   al,al
   1807ff932:	74 53                	je     0x1807ff987
   1807ff934:	48 8b 8e 90 4b 00 00 	mov    rcx,QWORD PTR [rsi+0x4b90]
   1807ff93b:	e8 90 04 df ff       	call   0x1805efdd0
   1807ff940:	48 85 c0             	test   rax,rax
   1807ff943:	74 37                	je     0x1807ff97c
   1807ff945:	48 8b 40 10          	mov    rax,QWORD PTR [rax+0x10]
   1807ff949:	48 85 c0             	test   rax,rax
   1807ff94c:	74 2e                	je     0x1807ff97c
   1807ff94e:	8b 50 10             	mov    edx,DWORD PTR [rax+0x10]
   1807ff951:	b9 ff 7f 00 00       	mov    ecx,0x7fff
   1807ff956:	8b 40 30             	mov    eax,DWORD PTR [rax+0x30]
   1807ff959:	44 8b c2             	mov    r8d,edx
   1807ff95c:	83 e0 01             	and    eax,0x1
   1807ff95f:	41 c1 e8 0f          	shr    r8d,0xf
   1807ff963:	44 2b c0             	sub    r8d,eax
   1807ff966:	8b c2                	mov    eax,edx
   1807ff968:	25 ff 7f 00 00       	and    eax,0x7fff
   1807ff96d:	41 c1 e0 0f          	shl    r8d,0xf
   1807ff971:	83 fa ff             	cmp    edx,0xffffffff
   1807ff974:	0f 45 c8             	cmovne ecx,eax
   1807ff977:	44 0b c1             	or     r8d,ecx
   1807ff97a:	eb 06                	jmp    0x1807ff982
   1807ff97c:	41 b8 ff ff ff ff    	mov    r8d,0xffffffff
   1807ff982:	44 3b c7             	cmp    r8d,edi
   1807ff985:	74 70                	je     0x1807ff9f7
   1807ff987:	8b 4d 77             	mov    ecx,DWORD PTR [rbp+0x77]
   1807ff98a:	66 0f 1f 44 00 00    	nop    WORD PTR [rax+rax*1+0x0]
   1807ff990:	4c 8b 05 69 44 02 03 	mov    r8,QWORD PTR [rip+0x3024469]        # 0x183823e00
   1807ff997:	41 3b 48 10          	cmp    ecx,DWORD PTR [r8+0x10]
   1807ff99b:	0f 84 0f ff ff ff    	je     0x1807ff8b0
   1807ff9a1:	b8 01 00 00 00       	mov    eax,0x1
   1807ff9a6:	41 0f 4c c5          	cmovl  eax,r13d
   1807ff9aa:	84 c0                	test   al,al
   1807ff9ac:	0f 89 fe fe ff ff    	jns    0x1807ff8b0
   1807ff9b2:	ff c1                	inc    ecx
   1807ff9b4:	89 4d 77             	mov    DWORD PTR [rbp+0x77],ecx
   1807ff9b7:	41 3b 48 10          	cmp    ecx,DWORD PTR [r8+0x10]
   1807ff9bb:	7d d3                	jge    0x1807ff990
   1807ff9bd:	e8 1e b9 51 01       	call   0x181d1b2e0
   1807ff9c2:	48 85 c0             	test   rax,rax
   1807ff9c5:	74 c0                	je     0x1807ff987
   1807ff9c7:	48 8b c8             	mov    rcx,rax
   1807ff9ca:	e8 81 3c 33 00       	call   0x180b33650
   1807ff9cf:	48 8b d8             	mov    rbx,rax
   1807ff9d2:	48 85 c0             	test   rax,rax
   1807ff9d5:	74 b0                	je     0x1807ff987
   1807ff9d7:	48 8b c8             	mov    rcx,rax
   1807ff9da:	e8 b1 69 4e 01       	call   0x181ce6390
   1807ff9df:	48 8b d0             	mov    rdx,rax
   1807ff9e2:	48 8d 4d 7b          	lea    rcx,[rbp+0x7b]
   1807ff9e6:	4c 8b c3             	mov    r8,rbx
   1807ff9e9:	e8 f2 8a 4e 01       	call   0x181ce84e0
   1807ff9ee:	84 c0                	test   al,al
   1807ff9f0:	74 95                	je     0x1807ff987
   1807ff9f2:	e9 ae fe ff ff       	jmp    0x1807ff8a5
   1807ff9f7:	41 0f 28 c1          	movaps xmm0,xmm9
   1807ff9fb:	f3 41 0f 58 c1       	addss  xmm0,xmm9
   1807ffa00:	f3 44 0f 5c c0       	subss  xmm8,xmm0
   1807ffa05:	49 8b 44 24 18       	mov    rax,QWORD PTR [r12+0x18]
   1807ffa0a:	48 8d 55 77          	lea    rdx,[rbp+0x77]
   1807ffa0e:	45 33 ff             	xor    r15d,r15d
   1807ffa11:	45 8b f7             	mov    r14d,r15d
   1807ffa14:	0f b6 88 48 03 00 00 	movzx  ecx,BYTE PTR [rax+0x348]
   1807ffa1b:	89 4d 6f             	mov    DWORD PTR [rbp+0x6f],ecx
   1807ffa1e:	48 8d 4d 6f          	lea    rcx,[rbp+0x6f]
   1807ffa22:	e8 99 85 05 00       	call   0x180857fc0
   1807ffa27:	48 8d 55 7f          	lea    rdx,[rbp+0x7f]
   1807ffa2b:	48 8d 4d 6f          	lea    rcx,[rbp+0x6f]
   1807ffa2f:	e8 cc bf 05 00       	call   0x18085ba00
   1807ffa34:	8b 4d 77             	mov    ecx,DWORD PTR [rbp+0x77]
   1807ffa37:	3b 4d 7f             	cmp    ecx,DWORD PTR [rbp+0x7f]
   1807ffa3a:	0f 84 92 00 00 00    	je     0x1807ffad2
   1807ffa40:	e8 9b b8 51 01       	call   0x181d1b2e0
   1807ffa45:	48 85 c0             	test   rax,rax
   1807ffa48:	74 0d                	je     0x1807ffa57
   1807ffa4a:	48 8b c8             	mov    rcx,rax
   1807ffa4d:	e8 fe 3b 33 00       	call   0x180b33650
   1807ffa52:	48 8b c8             	mov    rcx,rax
   1807ffa55:	eb 03                	jmp    0x1807ffa5a
   1807ffa57:	49 8b cf             	mov    rcx,r15
   1807ffa5a:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   1807ffa5d:	ff 90 30 05 00 00    	call   QWORD PTR [rax+0x530]
   1807ffa63:	0f 1f 40 00          	nop    DWORD PTR [rax+0x0]
   1807ffa67:	66 0f 1f 84 00 00 00 	nop    WORD PTR [rax+rax*1+0x0]
   1807ffa6e:	00 00 
   1807ffa70:	8b 4d 77             	mov    ecx,DWORD PTR [rbp+0x77]
   1807ffa73:	4c 8b 05 86 43 02 03 	mov    r8,QWORD PTR [rip+0x3024386]        # 0x183823e00
   1807ffa7a:	41 3b 48 10          	cmp    ecx,DWORD PTR [r8+0x10]
   1807ffa7e:	74 b7                	je     0x1807ffa37
   1807ffa80:	b8 01 00 00 00       	mov    eax,0x1
   1807ffa85:	41 0f 4c c5          	cmovl  eax,r13d
   1807ffa89:	84 c0                	test   al,al
   1807ffa8b:	79 aa                	jns    0x1807ffa37
   1807ffa8d:	ff c1                	inc    ecx
   1807ffa8f:	89 4d 77             	mov    DWORD PTR [rbp+0x77],ecx
   1807ffa92:	41 3b 48 10          	cmp    ecx,DWORD PTR [r8+0x10]
   1807ffa96:	7d db                	jge    0x1807ffa73
   1807ffa98:	e8 43 b8 51 01       	call   0x181d1b2e0
   1807ffa9d:	48 85 c0             	test   rax,rax
   1807ffaa0:	74 ce                	je     0x1807ffa70
   1807ffaa2:	48 8b c8             	mov    rcx,rax
   1807ffaa5:	e8 a6 3b 33 00       	call   0x180b33650
   1807ffaaa:	48 8b d8             	mov    rbx,rax
   1807ffaad:	48 85 c0             	test   rax,rax
   1807ffab0:	74 be                	je     0x1807ffa70
   1807ffab2:	48 8b c8             	mov    rcx,rax
   1807ffab5:	e8 d6 68 4e 01       	call   0x181ce6390
   1807ffaba:	48 8b d0             	mov    rdx,rax
   1807ffabd:	48 8d 4d 7b          	lea    rcx,[rbp+0x7b]
   1807ffac1:	4c 8b c3             	mov    r8,rbx
   1807ffac4:	e8 17 8a 4e 01       	call   0x181ce84e0
   1807ffac9:	84 c0                	test   al,al
   1807ffacb:	74 a3                	je     0x1807ffa70
   1807ffacd:	e9 62 ff ff ff       	jmp    0x1807ffa34
   1807ffad2:	49 8b 44 24 18       	mov    rax,QWORD PTR [r12+0x18]
   1807ffad7:	0f b6 88 48 03 00 00 	movzx  ecx,BYTE PTR [rax+0x348]
   1807ffade:	e8 bd 66 43 00       	call   0x180c361a0
   1807ffae3:	89 45 7b             	mov    DWORD PTR [rbp+0x7b],eax
   1807ffae6:	8b d8                	mov    ebx,eax
   1807ffae8:	48 8b 05 11 43 02 03 	mov    rax,QWORD PTR [rip+0x3024311]        # 0x183823e00
   1807ffaef:	41 8b cf             	mov    ecx,r15d
   1807ffaf2:	89 4d 77             	mov    DWORD PTR [rbp+0x77],ecx
   1807ffaf5:	8b 50 10             	mov    edx,DWORD PTR [rax+0x10]
   1807ffaf8:	85 d2                	test   edx,edx
   1807ffafa:	7e 44                	jle    0x1807ffb40
   1807ffafc:	e8 df b7 51 01       	call   0x181d1b2e0
   1807ffb01:	48 85 c0             	test   rax,rax
   1807ffb04:	74 2b                	je     0x1807ffb31
   1807ffb06:	48 8b c8             	mov    rcx,rax
   1807ffb09:	e8 42 3b 33 00       	call   0x180b33650
   1807ffb0e:	48 8b f0             	mov    rsi,rax
   1807ffb11:	48 85 c0             	test   rax,rax
   1807ffb14:	74 1b                	je     0x1807ffb31
   1807ffb16:	48 8b c8             	mov    rcx,rax
   1807ffb19:	e8 72 68 4e 01       	call   0x181ce6390
   1807ffb1e:	4c 8b c6             	mov    r8,rsi
   1807ffb21:	48 8d 4d 7b          	lea    rcx,[rbp+0x7b]
   1807ffb25:	48 8b d0             	mov    rdx,rax
   1807ffb28:	e8 b3 89 4e 01       	call   0x181ce84e0
   1807ffb2d:	84 c0                	test   al,al
   1807ffb2f:	75 36                	jne    0x1807ffb67
   1807ffb31:	8b 4d 77             	mov    ecx,DWORD PTR [rbp+0x77]
   1807ffb34:	0f 1f 40 00          	nop    DWORD PTR [rax+0x0]
   1807ffb38:	0f 1f 84 00 00 00 00 	nop    DWORD PTR [rax+rax*1+0x0]
   1807ffb3f:	00 
   1807ffb40:	4c 8b 05 b9 42 02 03 	mov    r8,QWORD PTR [rip+0x30242b9]        # 0x183823e00
   1807ffb47:	41 3b 48 10          	cmp    ecx,DWORD PTR [r8+0x10]
   1807ffb4b:	74 1a                	je     0x1807ffb67
   1807ffb4d:	b8 01 00 00 00       	mov    eax,0x1
   1807ffb52:	41 0f 4c c5          	cmovl  eax,r13d
   1807ffb56:	84 c0                	test   al,al
   1807ffb58:	79 0d                	jns    0x1807ffb67
   1807ffb5a:	ff c1                	inc    ecx
   1807ffb5c:	89 4d 77             	mov    DWORD PTR [rbp+0x77],ecx
   1807ffb5f:	41 3b 48 10          	cmp    ecx,DWORD PTR [r8+0x10]
   1807ffb63:	7d db                	jge    0x1807ffb40
   1807ffb65:	eb 95                	jmp    0x1807ffafc
   1807ffb67:	48 8b 0d 92 42 02 03 	mov    rcx,QWORD PTR [rip+0x3024292]        # 0x183823e00
   1807ffb6e:	8b 41 10             	mov    eax,DWORD PTR [rcx+0x10]
   1807ffb71:	89 45 7f             	mov    DWORD PTR [rbp+0x7f],eax
   1807ffb74:	89 9d 83 00 00 00    	mov    DWORD PTR [rbp+0x83],ebx
   1807ffb7a:	3b 41 10             	cmp    eax,DWORD PTR [rcx+0x10]
   1807ffb7d:	7d 41                	jge    0x1807ffbc0
   1807ffb7f:	8b c8                	mov    ecx,eax
   1807ffb81:	e8 5a b7 51 01       	call   0x181d1b2e0
   1807ffb86:	48 85 c0             	test   rax,rax
   1807ffb89:	74 2e                	je     0x1807ffbb9
   1807ffb8b:	48 8b c8             	mov    rcx,rax
   1807ffb8e:	e8 bd 3a 33 00       	call   0x180b33650
   1807ffb93:	48 8b d8             	mov    rbx,rax
   1807ffb96:	48 85 c0             	test   rax,rax
   1807ffb99:	74 1e                	je     0x1807ffbb9
   1807ffb9b:	48 8b c8             	mov    rcx,rax
   1807ffb9e:	e8 ed 67 4e 01       	call   0x181ce6390
   1807ffba3:	4c 8b c3             	mov    r8,rbx
   1807ffba6:	48 8d 8d 83 00 00 00 	lea    rcx,[rbp+0x83]
   1807ffbad:	48 8b d0             	mov    rdx,rax
   1807ffbb0:	e8 2b 89 4e 01       	call   0x181ce84e0
   1807ffbb5:	84 c0                	test   al,al
   1807ffbb7:	75 2c                	jne    0x1807ffbe5
   1807ffbb9:	8b 45 7f             	mov    eax,DWORD PTR [rbp+0x7f]
   1807ffbbc:	0f 1f 40 00          	nop    DWORD PTR [rax+0x0]
   1807ffbc0:	4c 8b 05 39 42 02 03 	mov    r8,QWORD PTR [rip+0x3024239]        # 0x183823e00
   1807ffbc7:	41 3b 40 10          	cmp    eax,DWORD PTR [r8+0x10]
   1807ffbcb:	74 1b                	je     0x1807ffbe8
   1807ffbcd:	b9 01 00 00 00       	mov    ecx,0x1
   1807ffbd2:	41 0f 4c cd          	cmovl  ecx,r13d
   1807ffbd6:	84 c9                	test   cl,cl
   1807ffbd8:	79 0e                	jns    0x1807ffbe8
   1807ffbda:	ff c0                	inc    eax
   1807ffbdc:	89 45 7f             	mov    DWORD PTR [rbp+0x7f],eax
   1807ffbdf:	41 3b 40 10          	cmp    eax,DWORD PTR [r8+0x10]
   1807ffbe3:	eb 98                	jmp    0x1807ffb7d
   1807ffbe5:	8b 45 7f             	mov    eax,DWORD PTR [rbp+0x7f]
   1807ffbe8:	8b 4d 77             	mov    ecx,DWORD PTR [rbp+0x77]
   1807ffbeb:	0f 1f 44 00 00       	nop    DWORD PTR [rax+rax*1+0x0]
   1807ffbf0:	3b c8                	cmp    ecx,eax
   1807ffbf2:	0f 84 a0 00 00 00    	je     0x1807ffc98
   1807ffbf8:	e8 e3 b6 51 01       	call   0x181d1b2e0
   1807ffbfd:	48 85 c0             	test   rax,rax
   1807ffc00:	74 0d                	je     0x1807ffc0f
   1807ffc02:	48 8b c8             	mov    rcx,rax
   1807ffc05:	e8 46 3a 33 00       	call   0x180b33650
   1807ffc0a:	48 8b c8             	mov    rcx,rax
   1807ffc0d:	eb 03                	jmp    0x1807ffc12
   1807ffc0f:	49 8b cf             	mov    rcx,r15
   1807ffc12:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   1807ffc15:	ff 90 30 05 00 00    	call   QWORD PTR [rax+0x530]
   1807ffc1b:	84 c0                	test   al,al
   1807ffc1d:	74 03                	je     0x1807ffc22
   1807ffc1f:	41 ff c6             	inc    r14d
   1807ffc22:	8b 4d 77             	mov    ecx,DWORD PTR [rbp+0x77]
   1807ffc25:	66 66 66 0f 1f 84 00 	data16 data16 nop WORD PTR [rax+rax*1+0x0]
   1807ffc2c:	00 00 00 00 
   1807ffc30:	4c 8b 05 c9 41 02 03 	mov    r8,QWORD PTR [rip+0x30241c9]        # 0x183823e00
   1807ffc37:	41 3b 48 10          	cmp    ecx,DWORD PTR [r8+0x10]
   1807ffc3b:	74 53                	je     0x1807ffc90
   1807ffc3d:	b8 01 00 00 00       	mov    eax,0x1
   1807ffc42:	41 0f 4c c5          	cmovl  eax,r13d
   1807ffc46:	84 c0                	test   al,al
   1807ffc48:	79 46                	jns    0x1807ffc90
   1807ffc4a:	ff c1                	inc    ecx
   1807ffc4c:	89 4d 77             	mov    DWORD PTR [rbp+0x77],ecx
   1807ffc4f:	41 3b 48 10          	cmp    ecx,DWORD PTR [r8+0x10]
   1807ffc53:	7d db                	jge    0x1807ffc30
   1807ffc55:	e8 86 b6 51 01       	call   0x181d1b2e0
   1807ffc5a:	48 85 c0             	test   rax,rax
   1807ffc5d:	74 c3                	je     0x1807ffc22
   1807ffc5f:	48 8b c8             	mov    rcx,rax
   1807ffc62:	e8 e9 39 33 00       	call   0x180b33650
   1807ffc67:	48 8b d8             	mov    rbx,rax
   1807ffc6a:	48 85 c0             	test   rax,rax
   1807ffc6d:	74 b3                	je     0x1807ffc22
   1807ffc6f:	48 8b c8             	mov    rcx,rax
   1807ffc72:	e8 19 67 4e 01       	call   0x181ce6390
   1807ffc77:	48 8b d0             	mov    rdx,rax
   1807ffc7a:	48 8d 4d 7b          	lea    rcx,[rbp+0x7b]
   1807ffc7e:	4c 8b c3             	mov    r8,rbx
   1807ffc81:	e8 5a 88 4e 01       	call   0x181ce84e0
   1807ffc86:	84 c0                	test   al,al
   1807ffc88:	74 98                	je     0x1807ffc22
   1807ffc8a:	8b 4d 77             	mov    ecx,DWORD PTR [rbp+0x77]
   1807ffc8d:	0f 1f 00             	nop    DWORD PTR [rax]
   1807ffc90:	8b 45 7f             	mov    eax,DWORD PTR [rbp+0x7f]
   1807ffc93:	e9 58 ff ff ff       	jmp    0x1807ffbf0
   1807ffc98:	45 85 f6             	test   r14d,r14d
   1807ffc9b:	75 69                	jne    0x1807ffd06
   1807ffc9d:	83 ff ff             	cmp    edi,0xffffffff
   1807ffca0:	74 4e                	je     0x1807ffcf0
   1807ffca2:	48 8b 15 a7 c2 1c 03 	mov    rdx,QWORD PTR [rip+0x31cc2a7]        # 0x1839cbf50
   1807ffca9:	48 85 d2             	test   rdx,rdx
   1807ffcac:	74 42                	je     0x1807ffcf0
   1807ffcae:	83 ff fe             	cmp    edi,0xfffffffe
   1807ffcb1:	74 30                	je     0x1807ffce3
   1807ffcb3:	8b cf                	mov    ecx,edi
   1807ffcb5:	81 e1 ff 7f 00 00    	and    ecx,0x7fff
   1807ffcbb:	8b c1                	mov    eax,ecx
   1807ffcbd:	48 c1 e8 09          	shr    rax,0x9
   1807ffcc1:	4c 8b 04 c2          	mov    r8,QWORD PTR [rdx+rax*8]
   1807ffcc5:	4d 85 c0             	test   r8,r8
   1807ffcc8:	74 19                	je     0x1807ffce3
   1807ffcca:	8b c1                	mov    eax,ecx
   1807ffccc:	25 ff 01 00 00       	and    eax,0x1ff
   1807ffcd1:	48 6b c8 70          	imul   rcx,rax,0x70
   1807ffcd5:	49 03 c8             	add    rcx,r8
   1807ffcd8:	74 09                	je     0x1807ffce3
   1807ffcda:	39 79 10             	cmp    DWORD PTR [rcx+0x10],edi
   1807ffcdd:	49 0f 45 cf          	cmovne rcx,r15
   1807ffce1:	eb 03                	jmp    0x1807ffce6
   1807ffce3:	49 8b cf             	mov    rcx,r15
   1807ffce6:	48 85 c9             	test   rcx,rcx
   1807ffce9:	74 05                	je     0x1807ffcf0
   1807ffceb:	48 8b 09             	mov    rcx,QWORD PTR [rcx]
   1807ffcee:	eb 03                	jmp    0x1807ffcf3
   1807ffcf0:	49 8b cf             	mov    rcx,r15
   1807ffcf3:	e8 a8 af 44 00       	call   0x180c4aca0
   1807ffcf8:	84 c0                	test   al,al
   1807ffcfa:	74 0a                	je     0x1807ffd06
   1807ffcfc:	f3 44 0f 59 cf       	mulss  xmm9,xmm7
   1807ffd01:	f3 45 0f 58 c1       	addss  xmm8,xmm9
   1807ffd06:	48 8b 0d fb 0a b2 03 	mov    rcx,QWORD PTR [rip+0x3b20afb]        # 0x184320808
   1807ffd0d:	e8 6e 78 22 00       	call   0x180a27580
   1807ffd12:	44 0f 28 4c 24 60    	movaps xmm9,XMMWORD PTR [rsp+0x60]
   1807ffd18:	84 c0                	test   al,al
   1807ffd1a:	74 47                	je     0x1807ffd63

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

00000001807ffd1c <.text+0x7fed1c>:
   1807ffd1c:	3b 3d 2e 32 46 03    	cmp    edi,DWORD PTR [rip+0x346322e]        # 0x183c62f50
   1807ffd22:	75 3f                	jne    0x1807ffd63
   1807ffd24:	41 8b d7             	mov    edx,r15d
   1807ffd27:	48 8d 4d 77          	lea    rcx,[rbp+0x77]
   1807ffd2b:	e8 f0 e5 20 00       	call   0x180a0e320
   1807ffd30:	0f 28 d7             	movaps xmm2,xmm7
   1807ffd33:	48 8d 15 1a 32 46 03 	lea    rdx,[rip+0x346321a]        # 0x183c62f54
   1807ffd3a:	48 8d 4d 7f          	lea    rcx,[rbp+0x7f]
   1807ffd3e:	48 8b d8             	mov    rbx,rax
   1807ffd41:	e8 3a 23 a5 ff       	call   0x180252080
   1807ffd46:	4c 8b c0             	mov    r8,rax
   1807ffd49:	48 8d 55 6f          	lea    rdx,[rbp+0x6f]
   1807ffd4d:	48 8b cb             	mov    rcx,rbx
   1807ffd50:	e8 6b 3c a5 ff       	call   0x1802539c0
   1807ffd55:	80 38 ff             	cmp    BYTE PTR [rax],0xff
   1807ffd58:	75 09                	jne    0x1807ffd63
   1807ffd5a:	f3 44 0f 10 15 25 76 	movss  xmm10,DWORD PTR [rip+0x21d7625]        # 0x1829d7388
   1807ffd61:	1d 02 
   1807ffd63:	f3 45 0f 58 d0       	addss  xmm10,xmm8
   1807ffd68:	44 0f 28 44 24 70    	movaps xmm8,XMMWORD PTR [rsp+0x70]
   1807ffd6e:	41 0f 28 c2          	movaps xmm0,xmm10
   1807ffd72:	eb 03                	jmp    0x1807ffd77

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

00000001807ffd74 <.text+0x7fed74>:
   1807ffd74:	0f 57 c0             	xorps  xmm0,xmm0
   1807ffd77:	0f 28 b4 24 90 00 00 	movaps xmm6,XMMWORD PTR [rsp+0x90]
   1807ffd7e:	00 
   1807ffd7f:	0f 28 bc 24 80 00 00 	movaps xmm7,XMMWORD PTR [rsp+0x80]
   1807ffd86:	00 
   1807ffd87:	44 0f 28 54 24 50    	movaps xmm10,XMMWORD PTR [rsp+0x50]
   1807ffd8d:	48 81 c4 a8 00 00 00 	add    rsp,0xa8
   1807ffd94:	41 5f                	pop    r15
   1807ffd96:	41 5e                	pop    r14
   1807ffd98:	41 5d                	pop    r13
   1807ffd9a:	41 5c                	pop    r12
   1807ffd9c:	5f                   	pop    rdi
   1807ffd9d:	5e                   	pop    rsi
   1807ffd9e:	5b                   	pop    rbx
   1807ffd9f:	5d                   	pop    rbp
   1807ffda0:	c3                   	ret
