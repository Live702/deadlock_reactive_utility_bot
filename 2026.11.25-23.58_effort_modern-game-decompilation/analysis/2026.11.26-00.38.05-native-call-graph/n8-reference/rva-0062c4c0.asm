
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

000000018062c4c0 <.text+0x62b4c0>:
   18062c4c0:	40 55                	rex push rbp
   18062c4c2:	56                   	push   rsi
   18062c4c3:	57                   	push   rdi
   18062c4c4:	48 81 ec 80 00 00 00 	sub    rsp,0x80
   18062c4cb:	48 8b 05 d6 e2 59 03 	mov    rax,QWORD PTR [rip+0x359e2d6]        # 0x183bca7a8
   18062c4d2:	48 8b ea             	mov    rbp,rdx
   18062c4d5:	48 8b f9             	mov    rdi,rcx
   18062c4d8:	be ff 7f 00 00       	mov    esi,0x7fff
   18062c4dd:	83 78 58 00          	cmp    DWORD PTR [rax+0x58],0x0
   18062c4e1:	0f 84 05 02 00 00    	je     0x18062c6ec
   18062c4e7:	48 8b 49 38          	mov    rcx,QWORD PTR [rcx+0x38]
   18062c4eb:	ba 00 00 02 00       	mov    edx,0x20000
   18062c4f0:	e8 2b 39 7f 00       	call   0x180e1fe20
   18062c4f5:	84 c0                	test   al,al
   18062c4f7:	0f 84 ef 01 00 00    	je     0x18062c6ec
   18062c4fd:	8b 4f 48             	mov    ecx,DWORD PTR [rdi+0x48]
   18062c500:	4c 8b 05 49 fa 39 03 	mov    r8,QWORD PTR [rip+0x339fa49]        # 0x1839cbf50

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

000000018062c507 <.text+0x62b507>:
   18062c507:	48 89 5c 24 78       	mov    QWORD PTR [rsp+0x78],rbx
   18062c50c:	4c 89 64 24 70       	mov    QWORD PTR [rsp+0x70],r12
   18062c511:	41 bc ff ff ff ff    	mov    r12d,0xffffffff
   18062c517:	4c 89 6c 24 68       	mov    QWORD PTR [rsp+0x68],r13
   18062c51c:	4c 89 74 24 60       	mov    QWORD PTR [rsp+0x60],r14
   18062c521:	4c 89 7c 24 58       	mov    QWORD PTR [rsp+0x58],r15
   18062c526:	0f 29 74 24 40       	movaps XMMWORD PTR [rsp+0x40],xmm6
   18062c52b:	83 f9 ff             	cmp    ecx,0xffffffff
   18062c52e:	74 6f                	je     0x18062c59f
   18062c530:	4d 85 c0             	test   r8,r8
   18062c533:	74 6a                	je     0x18062c59f
   18062c535:	83 f9 fe             	cmp    ecx,0xfffffffe
   18062c538:	74 65                	je     0x18062c59f
   18062c53a:	44 8b c9             	mov    r9d,ecx
   18062c53d:	44 23 ce             	and    r9d,esi
   18062c540:	41 8b c1             	mov    eax,r9d
   18062c543:	48 c1 e8 09          	shr    rax,0x9
   18062c547:	41 8b d1             	mov    edx,r9d
   18062c54a:	4d 8b 14 c0          	mov    r10,QWORD PTR [r8+rax*8]
   18062c54e:	4d 85 d2             	test   r10,r10
   18062c551:	74 4c                	je     0x18062c59f
   18062c553:	81 e2 ff 01 00 00    	and    edx,0x1ff
   18062c559:	48 6b c2 70          	imul   rax,rdx,0x70
   18062c55d:	49 03 c2             	add    rax,r10
   18062c560:	74 3d                	je     0x18062c59f
   18062c562:	39 48 10             	cmp    DWORD PTR [rax+0x10],ecx
   18062c565:	75 38                	jne    0x18062c59f
   18062c567:	41 8b c1             	mov    eax,r9d
   18062c56a:	41 8b d1             	mov    edx,r9d
   18062c56d:	48 c1 ea 09          	shr    rdx,0x9
   18062c571:	25 ff 01 00 00       	and    eax,0x1ff
   18062c576:	48 6b c8 70          	imul   rcx,rax,0x70
   18062c57a:	49 03 0c d0          	add    rcx,QWORD PTR [r8+rdx*8]
   18062c57e:	48 8d 94 24 a0 00 00 	lea    rdx,[rsp+0xa0]
   18062c585:	00 
   18062c586:	48 8b 09             	mov    rcx,QWORD PTR [rcx]
   18062c589:	e8 f2 ff ea 01       	call   0x1824dc580
   18062c58e:	4c 8b 05 bb f9 39 03 	mov    r8,QWORD PTR [rip+0x339f9bb]        # 0x1839cbf50
   18062c595:	44 8b ac 24 a0 00 00 	mov    r13d,DWORD PTR [rsp+0xa0]
   18062c59c:	00 
   18062c59d:	eb 03                	jmp    0x18062c5a2
   18062c59f:	45 8b ec             	mov    r13d,r12d
   18062c5a2:	8b 4f 48             	mov    ecx,DWORD PTR [rdi+0x48]
   18062c5a5:	4c 8d 35 fa 49 39 02 	lea    r14,[rip+0x23949fa]        # 0x1829c0fa6
   18062c5ac:	83 f9 ff             	cmp    ecx,0xffffffff
   18062c5af:	74 65                	je     0x18062c616
   18062c5b1:	4d 85 c0             	test   r8,r8
   18062c5b4:	74 60                	je     0x18062c616
   18062c5b6:	83 f9 fe             	cmp    ecx,0xfffffffe
   18062c5b9:	74 5b                	je     0x18062c616
   18062c5bb:	44 8b c9             	mov    r9d,ecx
   18062c5be:	44 23 ce             	and    r9d,esi
   18062c5c1:	41 8b c1             	mov    eax,r9d
   18062c5c4:	48 c1 e8 09          	shr    rax,0x9
   18062c5c8:	41 8b d1             	mov    edx,r9d
   18062c5cb:	4d 8b 14 c0          	mov    r10,QWORD PTR [r8+rax*8]
   18062c5cf:	4d 85 d2             	test   r10,r10
   18062c5d2:	74 42                	je     0x18062c616
   18062c5d4:	81 e2 ff 01 00 00    	and    edx,0x1ff
   18062c5da:	48 6b c2 70          	imul   rax,rdx,0x70
   18062c5de:	49 03 c2             	add    rax,r10
   18062c5e1:	74 33                	je     0x18062c616
   18062c5e3:	39 48 10             	cmp    DWORD PTR [rax+0x10],ecx
   18062c5e6:	75 2e                	jne    0x18062c616
   18062c5e8:	41 8b c1             	mov    eax,r9d
   18062c5eb:	41 8b c9             	mov    ecx,r9d
   18062c5ee:	25 ff 01 00 00       	and    eax,0x1ff
   18062c5f3:	48 c1 e9 09          	shr    rcx,0x9
   18062c5f7:	48 6b c0 70          	imul   rax,rax,0x70
   18062c5fb:	4d 8b fe             	mov    r15,r14
   18062c5fe:	49 03 04 c8          	add    rax,QWORD PTR [r8+rcx*8]
   18062c602:	48 8b 00             	mov    rax,QWORD PTR [rax]
   18062c605:	48 8b 48 10          	mov    rcx,QWORD PTR [rax+0x10]
   18062c609:	48 8b 41 20          	mov    rax,QWORD PTR [rcx+0x20]
   18062c60d:	48 85 c0             	test   rax,rax
   18062c610:	4c 0f 45 f8          	cmovne r15,rax
   18062c614:	eb 07                	jmp    0x18062c61d
   18062c616:	4c 8d 3d df ec 4d 02 	lea    r15,[rip+0x24decdf]        # 0x182b0b2fc
   18062c61d:	48 8b 47 38          	mov    rax,QWORD PTR [rdi+0x38]
   18062c621:	48 8d 8c 24 a8 00 00 	lea    rcx,[rsp+0xa8]
   18062c628:	00 
   18062c629:	48 8b 50 10          	mov    rdx,QWORD PTR [rax+0x10]
   18062c62d:	8b 52 38             	mov    edx,DWORD PTR [rdx+0x38]
   18062c630:	e8 eb 1c 3e 00       	call   0x180a0e320
   18062c635:	48 8d 8c 24 a8 00 00 	lea    rcx,[rsp+0xa8]
   18062c63c:	00 
   18062c63d:	e8 7e 29 c4 ff       	call   0x18026efc0
   18062c642:	0f 57 f6             	xorps  xmm6,xmm6
   18062c645:	f3 0f 5a f0          	cvtss2sd xmm6,xmm0
   18062c649:	48 85 ed             	test   rbp,rbp
   18062c64c:	74 29                	je     0x18062c677
   18062c64e:	48 8d 94 24 b0 00 00 	lea    rdx,[rsp+0xb0]
   18062c655:	00 
   18062c656:	48 8b cd             	mov    rcx,rbp
   18062c659:	e8 22 ff ea 01       	call   0x1824dc580
   18062c65e:	48 8b 45 10          	mov    rax,QWORD PTR [rbp+0x10]
   18062c662:	44 8b a4 24 b0 00 00 	mov    r12d,DWORD PTR [rsp+0xb0]
   18062c669:	00 
   18062c66a:	48 8b 48 20          	mov    rcx,QWORD PTR [rax+0x20]
   18062c66e:	48 85 c9             	test   rcx,rcx
   18062c671:	4c 0f 45 f1          	cmovne r14,rcx
   18062c675:	eb 07                	jmp    0x18062c67e
   18062c677:	4c 8d 35 7e ec 4d 02 	lea    r14,[rip+0x24dec7e]        # 0x182b0b2fc
   18062c67e:	48 8b 4f 38          	mov    rcx,QWORD PTR [rdi+0x38]
   18062c682:	48 8d 94 24 b8 00 00 	lea    rdx,[rsp+0xb8]
   18062c689:	00 
   18062c68a:	e8 f1 fe ea 01       	call   0x1824dc580
   18062c68f:	48 8b 4f 38          	mov    rcx,QWORD PTR [rdi+0x38]
   18062c693:	8b 9c 24 b8 00 00 00 	mov    ebx,DWORD PTR [rsp+0xb8]
   18062c69a:	48 8b 49 10          	mov    rcx,QWORD PTR [rcx+0x10]
   18062c69e:	e8 0d 16 e9 01       	call   0x1824bdcb0
   18062c6a3:	44 89 6c 24 38       	mov    DWORD PTR [rsp+0x38],r13d
   18062c6a8:	48 8d 0d 59 ec 4d 02 	lea    rcx,[rip+0x24dec59]        # 0x182b0b308
   18062c6af:	4c 89 7c 24 30       	mov    QWORD PTR [rsp+0x30],r15
   18062c6b4:	4d 8b ce             	mov    r9,r14
   18062c6b7:	f2 0f 11 74 24 28    	movsd  QWORD PTR [rsp+0x28],xmm6
   18062c6bd:	44 8b c3             	mov    r8d,ebx
   18062c6c0:	48 8b d0             	mov    rdx,rax
   18062c6c3:	44 89 64 24 20       	mov    DWORD PTR [rsp+0x20],r12d
   18062c6c8:	ff 15 92 6c 37 02    	call   QWORD PTR [rip+0x2376c92]        # 0x1829a3360
   18062c6ce:	0f 28 74 24 40       	movaps xmm6,XMMWORD PTR [rsp+0x40]
   18062c6d3:	4c 8b 7c 24 58       	mov    r15,QWORD PTR [rsp+0x58]
   18062c6d8:	4c 8b 74 24 60       	mov    r14,QWORD PTR [rsp+0x60]
   18062c6dd:	4c 8b 6c 24 68       	mov    r13,QWORD PTR [rsp+0x68]
   18062c6e2:	4c 8b 64 24 70       	mov    r12,QWORD PTR [rsp+0x70]
   18062c6e7:	48 8b 5c 24 78       	mov    rbx,QWORD PTR [rsp+0x78]

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

000000018062c6ec <.text+0x62b6ec>:
   18062c6ec:	8b 57 48             	mov    edx,DWORD PTR [rdi+0x48]
   18062c6ef:	33 c9                	xor    ecx,ecx
   18062c6f1:	83 fa ff             	cmp    edx,0xffffffff
   18062c6f4:	74 49                	je     0x18062c73f
   18062c6f6:	4c 8b 0d 53 f8 39 03 	mov    r9,QWORD PTR [rip+0x339f853]        # 0x1839cbf50
   18062c6fd:	4d 85 c9             	test   r9,r9
   18062c700:	74 3d                	je     0x18062c73f
   18062c702:	83 fa fe             	cmp    edx,0xfffffffe
   18062c705:	74 2d                	je     0x18062c734
   18062c707:	8b c2                	mov    eax,edx
   18062c709:	23 c6                	and    eax,esi
   18062c70b:	44 8b c0             	mov    r8d,eax
   18062c70e:	48 c1 e8 09          	shr    rax,0x9
   18062c712:	4d 8b 14 c1          	mov    r10,QWORD PTR [r9+rax*8]
   18062c716:	4d 85 d2             	test   r10,r10
   18062c719:	74 19                	je     0x18062c734
   18062c71b:	41 81 e0 ff 01 00 00 	and    r8d,0x1ff
   18062c722:	49 6b c0 70          	imul   rax,r8,0x70
   18062c726:	49 03 c2             	add    rax,r10
   18062c729:	74 09                	je     0x18062c734
   18062c72b:	39 50 10             	cmp    DWORD PTR [rax+0x10],edx
   18062c72e:	48 0f 45 c1          	cmovne rax,rcx
   18062c732:	eb 03                	jmp    0x18062c737
   18062c734:	48 8b c1             	mov    rax,rcx
   18062c737:	48 85 c0             	test   rax,rax
   18062c73a:	74 03                	je     0x18062c73f
   18062c73c:	48 8b 08             	mov    rcx,QWORD PTR [rax]
   18062c73f:	48 3b cd             	cmp    rcx,rbp
   18062c742:	74 5d                	je     0x18062c7a1
   18062c744:	48 85 ed             	test   rbp,rbp
   18062c747:	74 2a                	je     0x18062c773
   18062c749:	48 8b 45 10          	mov    rax,QWORD PTR [rbp+0x10]
   18062c74d:	48 85 c0             	test   rax,rax
   18062c750:	74 21                	je     0x18062c773
   18062c752:	8b 48 10             	mov    ecx,DWORD PTR [rax+0x10]
   18062c755:	8b d1                	mov    edx,ecx
   18062c757:	8b 40 30             	mov    eax,DWORD PTR [rax+0x30]
   18062c75a:	83 e0 01             	and    eax,0x1
   18062c75d:	c1 ea 0f             	shr    edx,0xf
   18062c760:	2b d0                	sub    edx,eax
   18062c762:	8b c1                	mov    eax,ecx
   18062c764:	23 c6                	and    eax,esi
   18062c766:	c1 e2 0f             	shl    edx,0xf
   18062c769:	83 f9 ff             	cmp    ecx,0xffffffff
   18062c76c:	0f 45 f0             	cmovne esi,eax
   18062c76f:	0b d6                	or     edx,esi
   18062c771:	eb 05                	jmp    0x18062c778
   18062c773:	ba ff ff ff ff       	mov    edx,0xffffffff
   18062c778:	89 57 48             	mov    DWORD PTR [rdi+0x48],edx
   18062c77b:	48 8d 8c 24 a0 00 00 	lea    rcx,[rsp+0xa0]
   18062c782:	00 
   18062c783:	48 8b 47 38          	mov    rax,QWORD PTR [rdi+0x38]
   18062c787:	48 8b 50 10          	mov    rdx,QWORD PTR [rax+0x10]
   18062c78b:	8b 52 38             	mov    edx,DWORD PTR [rdx+0x38]
   18062c78e:	e8 8d 1b 3e 00       	call   0x180a0e320
   18062c793:	f3 0f 10 84 24 a0 00 	movss  xmm0,DWORD PTR [rsp+0xa0]
   18062c79a:	00 00 
   18062c79c:	f3 0f 11 47 4c       	movss  DWORD PTR [rdi+0x4c],xmm0
   18062c7a1:	48 81 c4 80 00 00 00 	add    rsp,0x80
   18062c7a8:	5f                   	pop    rdi
   18062c7a9:	5e                   	pop    rsi
   18062c7aa:	5d                   	pop    rbp
   18062c7ab:	c3                   	ret
