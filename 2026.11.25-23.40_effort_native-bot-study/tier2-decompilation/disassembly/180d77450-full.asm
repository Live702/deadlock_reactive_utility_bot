
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180d77450 <.text+0xd76450>:
   180d77450:	40 55                	rex push rbp
   180d77452:	41 56                	push   r14
   180d77454:	48 8d 6c 24 b1       	lea    rbp,[rsp-0x4f]
   180d77459:	48 81 ec 98 00 00 00 	sub    rsp,0x98
   180d77460:	4c 8b f1             	mov    r14,rcx
   180d77463:	e8 f8 d0 fb ff       	call   0x180d34560
   180d77468:	48 8b c8             	mov    rcx,rax
   180d7746b:	48 8b 10             	mov    rdx,QWORD PTR [rax]
   180d7746e:	ff 92 d8 00 00 00    	call   QWORD PTR [rdx+0xd8]
   180d77474:	85 c0                	test   eax,eax
   180d77476:	7f 0d                	jg     0x180d77485
   180d77478:	33 c0                	xor    eax,eax
   180d7747a:	48 81 c4 98 00 00 00 	add    rsp,0x98
   180d77481:	41 5e                	pop    r14
   180d77483:	5d                   	pop    rbp
   180d77484:	c3                   	ret

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180d77485 <.text+0xd76485>:
   180d77485:	48 89 9c 24 b0 00 00 	mov    QWORD PTR [rsp+0xb0],rbx
   180d7748c:	00 
   180d7748d:	48 8d 55 07          	lea    rdx,[rbp+0x7]

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180d77491 <.text+0xd76491>:
   180d77491:	48 89 bc 24 c8 00 00 	mov    QWORD PTR [rsp+0xc8],rdi
   180d77498:	00 
   180d77499:	49 8b ce             	mov    rcx,r14
   180d7749c:	4c 89 a4 24 90 00 00 	mov    QWORD PTR [rsp+0x90],r12
   180d774a3:	00 
   180d774a4:	4c 89 ac 24 88 00 00 	mov    QWORD PTR [rsp+0x88],r13
   180d774ab:	00 
   180d774ac:	45 33 ed             	xor    r13d,r13d
   180d774af:	4c 89 bc 24 80 00 00 	mov    QWORD PTR [rsp+0x80],r15
   180d774b6:	00 
   180d774b7:	4c 89 6d 0f          	mov    QWORD PTR [rbp+0xf],r13
   180d774bb:	4c 89 6d 17          	mov    QWORD PTR [rbp+0x17],r13
   180d774bf:	44 89 6d 07          	mov    DWORD PTR [rbp+0x7],r13d
   180d774c3:	0f 29 74 24 70       	movaps XMMWORD PTR [rsp+0x70],xmm6
   180d774c8:	e8 73 df fb ff       	call   0x180d35440
   180d774cd:	49 8b 86 20 03 00 00 	mov    rax,QWORD PTR [r14+0x320]
   180d774d4:	48 8d 4d 6f          	lea    rcx,[rbp+0x6f]
   180d774d8:	49 8b d6             	mov    rdx,r14
   180d774db:	f3 0f 10 b0 24 03 00 	movss  xmm6,DWORD PTR [rax+0x324]
   180d774e2:	00 
   180d774e3:	f3 0f 59 f6          	mulss  xmm6,xmm6
   180d774e7:	e8 34 7c 8a ff       	call   0x18061f120
   180d774ec:	48 8d 55 f7          	lea    rdx,[rbp-0x9]
   180d774f0:	48 8d 4d 6f          	lea    rcx,[rbp+0x6f]
   180d774f4:	e8 97 65 8b ff       	call   0x18062da90
   180d774f9:	4c 8b 45 ff          	mov    r8,QWORD PTR [rbp-0x1]
   180d774fd:	48 8d 1d cc ae d9 01 	lea    rbx,[rip+0x1d9aecc]        # 0x182b123d0
   180d77504:	8b 45 f7             	mov    eax,DWORD PTR [rbp-0x9]
   180d77507:	44 8b 3d f2 46 83 03 	mov    r15d,DWORD PTR [rip+0x38346f2]        # 0x1845abc00
   180d7750e:	65 4c 8b 24 25 58 00 	mov    r12,QWORD PTR gs:0x58
   180d77515:	00 00 
   180d77517:	4c 89 45 ef          	mov    QWORD PTR [rbp-0x11],r8
   180d7751b:	89 45 e7             	mov    DWORD PTR [rbp-0x19],eax
   180d7751e:	41 bd 48 4b 00 00    	mov    r13d,0x4b48
   180d77524:	48 89 b4 24 c0 00 00 	mov    QWORD PTR [rsp+0xc0],rsi
   180d7752b:	00 
   180d7752c:	0f 1f 40 00          	nop    DWORD PTR [rax+0x0]
   180d77530:	83 7d e7 ff          	cmp    DWORD PTR [rbp-0x19],0xffffffff
   180d77534:	0f 84 ee 01 00 00    	je     0x180d77728
   180d7753a:	4b 8b 04 fc          	mov    rax,QWORD PTR [r12+r15*8]
   180d7753e:	41 8b 44 05 00       	mov    eax,DWORD PTR [r13+rax*1+0x0]
   180d77543:	39 05 4f db 01 03    	cmp    DWORD PTR [rip+0x301db4f],eax        # 0x183d95098
   180d77549:	0f 8f a3 02 00 00    	jg     0x180d777f2
   180d7754f:	eb 04                	jmp    0x180d77555
   180d77551:	4c 8b 45 ef          	mov    r8,QWORD PTR [rbp-0x11]
   180d77555:	4d 85 c0             	test   r8,r8
   180d77558:	75 09                	jne    0x180d77563
   180d7755a:	48 8d 0d 27 db 01 03 	lea    rcx,[rip+0x301db27]        # 0x183d95088
   180d77561:	eb 1d                	jmp    0x180d77580
   180d77563:	49 8b 00             	mov    rax,QWORD PTR [r8]
   180d77566:	49 8b c8             	mov    rcx,r8
   180d77569:	8b 55 e7             	mov    edx,DWORD PTR [rbp-0x19]
   180d7756c:	ff 90 18 01 00 00    	call   QWORD PTR [rax+0x118]
   180d77572:	48 85 c0             	test   rax,rax
   180d77575:	48 8d 0d 0c db 01 03 	lea    rcx,[rip+0x301db0c]        # 0x183d95088
   180d7757c:	48 0f 45 c8          	cmovne rcx,rax
   180d77580:	e8 ab 7f 8a ff       	call   0x18061f530
   180d77585:	48 8b f8             	mov    rdi,rax
   180d77588:	48 85 c0             	test   rax,rax
   180d7758b:	0f 84 85 01 00 00    	je     0x180d77716
   180d77591:	48 8b 10             	mov    rdx,QWORD PTR [rax]
   180d77594:	48 8b c8             	mov    rcx,rax
   180d77597:	ff 92 30 05 00 00    	call   QWORD PTR [rdx+0x530]
   180d7759d:	84 c0                	test   al,al
   180d7759f:	0f 84 71 01 00 00    	je     0x180d77716
   180d775a5:	48 8b 17             	mov    rdx,QWORD PTR [rdi]
   180d775a8:	48 8b cf             	mov    rcx,rdi
   180d775ab:	ff 92 38 05 00 00    	call   QWORD PTR [rdx+0x538]
   180d775b1:	84 c0                	test   al,al
   180d775b3:	0f 84 5d 01 00 00    	je     0x180d77716
   180d775b9:	48 8b 07             	mov    rax,QWORD PTR [rdi]
   180d775bc:	48 8b cf             	mov    rcx,rdi
   180d775bf:	ff 90 d8 0c 00 00    	call   QWORD PTR [rax+0xcd8]
   180d775c5:	84 c0                	test   al,al
   180d775c7:	0f 85 49 01 00 00    	jne    0x180d77716
   180d775cd:	48 8b cf             	mov    rcx,rdi
   180d775d0:	e8 bb 55 0a 00       	call   0x180e1cb90
   180d775d5:	49 8b ce             	mov    rcx,r14
   180d775d8:	48 8b d8             	mov    rbx,rax
   180d775db:	e8 b0 55 0a 00       	call   0x180e1cb90
   180d775e0:	f3 0f 10 13          	movss  xmm2,DWORD PTR [rbx]
   180d775e4:	f3 0f 10 5b 04       	movss  xmm3,DWORD PTR [rbx+0x4]
   180d775e9:	f2 0f 10 08          	movsd  xmm1,QWORD PTR [rax]
   180d775ed:	0f 28 c1             	movaps xmm0,xmm1
   180d775f0:	f3 0f 5c d1          	subss  xmm2,xmm1
   180d775f4:	f3 0f 10 4b 08       	movss  xmm1,DWORD PTR [rbx+0x8]
   180d775f9:	f3 0f 5c 48 08       	subss  xmm1,DWORD PTR [rax+0x8]
   180d775fe:	0f c6 c0 55          	shufps xmm0,xmm0,0x55
   180d77602:	f3 0f 5c d8          	subss  xmm3,xmm0
   180d77606:	f3 0f 59 d2          	mulss  xmm2,xmm2
   180d7760a:	f3 0f 59 c9          	mulss  xmm1,xmm1
   180d7760e:	f3 0f 59 db          	mulss  xmm3,xmm3
   180d77612:	f3 0f 58 da          	addss  xmm3,xmm2
   180d77616:	f3 0f 58 d9          	addss  xmm3,xmm1
   180d7761a:	0f 2f de             	comiss xmm3,xmm6
   180d7761d:	0f 87 ec 00 00 00    	ja     0x180d7770f
   180d77623:	49 8b 06             	mov    rax,QWORD PTR [r14]
   180d77626:	48 8b d7             	mov    rdx,rdi
   180d77629:	49 8b ce             	mov    rcx,r14
   180d7762c:	f3 0f 11 5d ff       	movss  DWORD PTR [rbp-0x1],xmm3
   180d77631:	48 89 7d f7          	mov    QWORD PTR [rbp-0x9],rdi
   180d77635:	ff 90 58 10 00 00    	call   QWORD PTR [rax+0x1058]
   180d7763b:	8b 4d 17             	mov    ecx,DWORD PTR [rbp+0x17]
   180d7763e:	89 45 03             	mov    DWORD PTR [rbp+0x3],eax
   180d77641:	48 63 45 07          	movsxd rax,DWORD PTR [rbp+0x7]
   180d77645:	48 8b f0             	mov    rsi,rax
   180d77648:	3b c1                	cmp    eax,ecx
   180d7764a:	0f 85 a8 00 00 00    	jne    0x180d776f8
   180d77650:	8b 55 1b             	mov    edx,DWORD PTR [rbp+0x1b]
   180d77653:	0f ba e2 1e          	bt     edx,0x1e
   180d77657:	0f 82 9b 00 00 00    	jb     0x180d776f8
   180d7765d:	81 f9 fe ff ff 7f    	cmp    ecx,0x7ffffffe
   180d77663:	7e 11                	jle    0x180d77676
   180d77665:	ba 01 00 00 00       	mov    edx,0x1
   180d7766a:	ff 15 c0 bc c2 01    	call   QWORD PTR [rip+0x1c2bcc0]        # 0x1829a3330
   180d77670:	8b 55 1b             	mov    edx,DWORD PTR [rbp+0x1b]
   180d77673:	8b 4d 17             	mov    ecx,DWORD PTR [rbp+0x17]
   180d77676:	8d 79 01             	lea    edi,[rcx+0x1]
   180d77679:	81 e2 ff ff ff 3f    	and    edx,0x3fffffff
   180d7767f:	44 8b c7             	mov    r8d,edi
   180d77682:	41 b9 10 00 00 00    	mov    r9d,0x10
   180d77688:	ff 15 b2 bc c2 01    	call   QWORD PTR [rip+0x1c2bcb2]        # 0x1829a3340
   180d7768e:	8b d8                	mov    ebx,eax
   180d77690:	3b c7                	cmp    eax,edi
   180d77692:	7d 1e                	jge    0x180d776b2
   180d77694:	85 c0                	test   eax,eax
   180d77696:	75 0c                	jne    0x180d776a4
   180d77698:	83 ff ff             	cmp    edi,0xffffffff
   180d7769b:	7f 07                	jg     0x180d776a4
   180d7769d:	bb ff ff ff ff       	mov    ebx,0xffffffff
   180d776a2:	eb 0e                	jmp    0x180d776b2
   180d776a4:	8d 04 3b             	lea    eax,[rbx+rdi*1]
   180d776a7:	99                   	cdq
   180d776a8:	2b c2                	sub    eax,edx
   180d776aa:	d1 f8                	sar    eax,1
   180d776ac:	8b d8                	mov    ebx,eax
   180d776ae:	3b c7                	cmp    eax,edi
   180d776b0:	7c f2                	jl     0x180d776a4
   180d776b2:	4c 63 4d 17          	movsxd r9,DWORD PTR [rbp+0x17]
   180d776b6:	48 8b 4d 0f          	mov    rcx,QWORD PTR [rbp+0xf]
   180d776ba:	49 c1 e1 04          	shl    r9,0x4
   180d776be:	f7 45 1b 00 00 00 c0 	test   DWORD PTR [rbp+0x1b],0xc0000000
   180d776c5:	4c 63 c3             	movsxd r8,ebx
   180d776c8:	0f 94 c2             	sete   dl
   180d776cb:	49 c1 e0 04          	shl    r8,0x4
   180d776cf:	ff 15 63 bc c2 01    	call   QWORD PTR [rip+0x1c2bc63]        # 0x1829a3338
   180d776d5:	8b 4d 1b             	mov    ecx,DWORD PTR [rbp+0x1b]
   180d776d8:	48 8b d0             	mov    rdx,rax
   180d776db:	48 89 45 0f          	mov    QWORD PTR [rbp+0xf],rax
   180d776df:	f7 c1 00 00 00 c0    	test   ecx,0xc0000000
   180d776e5:	74 09                	je     0x180d776f0
   180d776e7:	81 e1 ff ff ff 3f    	and    ecx,0x3fffffff
   180d776ed:	89 4d 1b             	mov    DWORD PTR [rbp+0x1b],ecx
   180d776f0:	8b 45 07             	mov    eax,DWORD PTR [rbp+0x7]
   180d776f3:	89 5d 17             	mov    DWORD PTR [rbp+0x17],ebx
   180d776f6:	eb 04                	jmp    0x180d776fc
   180d776f8:	48 8b 55 0f          	mov    rdx,QWORD PTR [rbp+0xf]
   180d776fc:	0f 10 45 f7          	movups xmm0,XMMWORD PTR [rbp-0x9]
   180d77700:	ff c0                	inc    eax
   180d77702:	89 45 07             	mov    DWORD PTR [rbp+0x7],eax
   180d77705:	48 8b c6             	mov    rax,rsi
   180d77708:	48 03 c0             	add    rax,rax
   180d7770b:	0f 11 04 c2          	movups XMMWORD PTR [rdx+rax*8],xmm0
   180d7770f:	48 8d 1d ba ac d9 01 	lea    rbx,[rip+0x1d9acba]        # 0x182b123d0
   180d77716:	48 8d 4d e7          	lea    rcx,[rbp-0x19]
   180d7771a:	e8 71 7e 8a ff       	call   0x18061f590
   180d7771f:	4c 8b 45 ef          	mov    r8,QWORD PTR [rbp-0x11]
   180d77723:	e9 08 fe ff ff       	jmp    0x180d77530
   180d77728:	48 63 45 07          	movsxd rax,DWORD PTR [rbp+0x7]
   180d7772c:	48 8b 4d 0f          	mov    rcx,QWORD PTR [rbp+0xf]
   180d77730:	44 0f b6 4d 6f       	movzx  r9d,BYTE PTR [rbp+0x6f]
   180d77735:	48 c1 e0 04          	shl    rax,0x4
   180d77739:	4c 8b c0             	mov    r8,rax
   180d7773c:	49 c1 f8 04          	sar    r8,0x4
   180d77740:	48 8d 14 01          	lea    rdx,[rcx+rax*1]
   180d77744:	e8 57 df fe ff       	call   0x180d656a0
   180d77749:	83 7d 07 00          	cmp    DWORD PTR [rbp+0x7],0x0
   180d7774d:	41 bd 00 00 00 00    	mov    r13d,0x0
   180d77753:	48 8b 55 0f          	mov    rdx,QWORD PTR [rbp+0xf]
   180d77757:	0f 28 74 24 70       	movaps xmm6,XMMWORD PTR [rsp+0x70]
   180d7775c:	4c 8b bc 24 80 00 00 	mov    r15,QWORD PTR [rsp+0x80]
   180d77763:	00 
   180d77764:	4c 8b a4 24 90 00 00 	mov    r12,QWORD PTR [rsp+0x90]
   180d7776b:	00 
   180d7776c:	48 8b bc 24 c8 00 00 	mov    rdi,QWORD PTR [rsp+0xc8]
   180d77773:	00 
   180d77774:	48 8b b4 24 c0 00 00 	mov    rsi,QWORD PTR [rsp+0xc0]
   180d7777b:	00 
   180d7777c:	74 05                	je     0x180d77783

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180d7777e <.text+0xd7677e>:
   180d7777e:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
   180d77781:	eb 03                	jmp    0x180d77786
   180d77783:	49 8b dd             	mov    rbx,r13
   180d77786:	8b 45 1b             	mov    eax,DWORD PTR [rbp+0x1b]
   180d77789:	44 89 6d 07          	mov    DWORD PTR [rbp+0x7],r13d
   180d7778d:	a9 00 00 00 c0       	test   eax,0xc0000000
   180d77792:	75 23                	jne    0x180d777b7
   180d77794:	48 85 d2             	test   rdx,rdx
   180d77797:	74 1a                	je     0x180d777b3
   180d77799:	48 8b 05 78 bd c2 01 	mov    rax,QWORD PTR [rip+0x1c2bd78]        # 0x1829a3518
   180d777a0:	48 8b 08             	mov    rcx,QWORD PTR [rax]
   180d777a3:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   180d777a6:	ff 50 18             	call   QWORD PTR [rax+0x18]
   180d777a9:	8b 45 1b             	mov    eax,DWORD PTR [rbp+0x1b]
   180d777ac:	49 8b d5             	mov    rdx,r13
   180d777af:	48 89 55 0f          	mov    QWORD PTR [rbp+0xf],rdx
   180d777b3:	44 89 6d 17          	mov    DWORD PTR [rbp+0x17],r13d
   180d777b7:	4c 8b ac 24 88 00 00 	mov    r13,QWORD PTR [rsp+0x88]
   180d777be:	00 
   180d777bf:	a9 00 00 00 c0       	test   eax,0xc0000000
   180d777c4:	75 16                	jne    0x180d777dc

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180d777c6 <.text+0xd767c6>:
   180d777c6:	48 85 d2             	test   rdx,rdx
   180d777c9:	74 11                	je     0x180d777dc
   180d777cb:	48 8b 0d 46 bd c2 01 	mov    rcx,QWORD PTR [rip+0x1c2bd46]        # 0x1829a3518
   180d777d2:	48 8b 09             	mov    rcx,QWORD PTR [rcx]
   180d777d5:	4c 8b 01             	mov    r8,QWORD PTR [rcx]
   180d777d8:	41 ff 50 18          	call   QWORD PTR [r8+0x18]
   180d777dc:	48 8b c3             	mov    rax,rbx
   180d777df:	48 8b 9c 24 b0 00 00 	mov    rbx,QWORD PTR [rsp+0xb0]
   180d777e6:	00 
   180d777e7:	48 81 c4 98 00 00 00 	add    rsp,0x98
   180d777ee:	41 5e                	pop    r14
   180d777f0:	5d                   	pop    rbp
   180d777f1:	c3                   	ret

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180d777f2 <.text+0xd767f2>:
   180d777f2:	48 8d 0d 9f d8 01 03 	lea    rcx,[rip+0x301d89f]        # 0x183d95098
   180d777f9:	e8 be 5a b5 01       	call   0x1828cd2bc
   180d777fe:	83 3d 93 d8 01 03 ff 	cmp    DWORD PTR [rip+0x301d893],0xffffffff        # 0x183d95098
   180d77805:	0f 85 46 fd ff ff    	jne    0x180d77551
   180d7780b:	48 8d 0d ee 28 bd 01 	lea    rcx,[rip+0x1bd28ee]        # 0x18294a100
   180d77812:	48 89 1d 6f d8 01 03 	mov    QWORD PTR [rip+0x301d86f],rbx        # 0x183d95088
   180d77819:	c7 05 6d d8 01 03 ff 	mov    DWORD PTR [rip+0x301d86d],0xffffffff        # 0x183d95090
   180d77820:	ff ff ff 
   180d77823:	e8 90 5e b5 01       	call   0x1828cd6b8
   180d77828:	48 8d 0d 69 d8 01 03 	lea    rcx,[rip+0x301d869]        # 0x183d95098
   180d7782f:	e8 1c 5a b5 01       	call   0x1828cd250
   180d77834:	e9 18 fd ff ff       	jmp    0x180d77551
