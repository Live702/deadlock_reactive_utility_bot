
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

00000001806ef5c0 <.text+0x6ee5c0>:
   1806ef5c0:	48 89 5c 24 18       	mov    QWORD PTR [rsp+0x18],rbx
   1806ef5c5:	56                   	push   rsi
   1806ef5c6:	57                   	push   rdi
   1806ef5c7:	41 56                	push   r14
   1806ef5c9:	48 83 ec 60          	sub    rsp,0x60
   1806ef5cd:	48 8b f1             	mov    rsi,rcx
   1806ef5d0:	49 8b d8             	mov    rbx,r8
   1806ef5d3:	48 8b 49 38          	mov    rcx,QWORD PTR [rcx+0x38]
   1806ef5d7:	4c 8b f2             	mov    r14,rdx
   1806ef5da:	4c 8b c2             	mov    r8,rdx
   1806ef5dd:	49 8b f9             	mov    rdi,r9
   1806ef5e0:	48 8b 56 60          	mov    rdx,QWORD PTR [rsi+0x60]
   1806ef5e4:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   1806ef5e7:	ff 90 20 0c 00 00    	call   QWORD PTR [rax+0xc20]
   1806ef5ed:	48 8b 46 38          	mov    rax,QWORD PTR [rsi+0x38]
   1806ef5f1:	48 8d 8c 24 80 00 00 	lea    rcx,[rsp+0x80]
   1806ef5f8:	00 
   1806ef5f9:	48 8b 50 10          	mov    rdx,QWORD PTR [rax+0x10]
   1806ef5fd:	8b 52 38             	mov    edx,DWORD PTR [rdx+0x38]
   1806ef600:	e8 1b ed 31 00       	call   0x180a0e320
   1806ef605:	f3 0f 10 84 24 80 00 	movss  xmm0,DWORD PTR [rsp+0x80]
   1806ef60c:	00 00 
   1806ef60e:	33 c9                	xor    ecx,ecx
   1806ef610:	f3 0f 11 46 50       	movss  DWORD PTR [rsi+0x50],xmm0
   1806ef615:	48 ba 00 00 00 00 01 	movabs rdx,0x100000000
   1806ef61c:	00 00 00 
   1806ef61f:	f3 0f 11 46 54       	movss  DWORD PTR [rsi+0x54],xmm0
   1806ef624:	66 c7 46 5a 00 00    	mov    WORD PTR [rsi+0x5a],0x0
   1806ef62a:	48 8b 03             	mov    rax,QWORD PTR [rbx]
   1806ef62d:	48 89 46 70          	mov    QWORD PTR [rsi+0x70],rax
   1806ef631:	48 8b 07             	mov    rax,QWORD PTR [rdi]
   1806ef634:	48 89 46 78          	mov    QWORD PTR [rsi+0x78],rax
   1806ef638:	48 89 4e 48          	mov    QWORD PTR [rsi+0x48],rcx
   1806ef63c:	89 4e 5c             	mov    DWORD PTR [rsi+0x5c],ecx
   1806ef63f:	4c 89 76 60          	mov    QWORD PTR [rsi+0x60],r14
   1806ef643:	48 8b 05 56 2f 54 03 	mov    rax,QWORD PTR [rip+0x3542f56]        # 0x183c325a0
   1806ef64a:	48 89 46 68          	mov    QWORD PTR [rsi+0x68],rax
   1806ef64e:	48 89 8c 24 88 00 00 	mov    QWORD PTR [rsp+0x88],rcx
   1806ef655:	00 
   1806ef656:	48 8b 4e 38          	mov    rcx,QWORD PTR [rsi+0x38]
   1806ef65a:	e8 c1 07 73 00       	call   0x180e1fe20
   1806ef65f:	48 8d 1d 40 19 2d 02 	lea    rbx,[rip+0x22d1940]        # 0x1829c0fa6
   1806ef666:	84 c0                	test   al,al
   1806ef668:	74 5d                	je     0x1806ef6c7
   1806ef66a:	48 8b 84 24 88 00 00 	mov    rax,QWORD PTR [rsp+0x88]
   1806ef671:	00 
   1806ef672:	48 85 c0             	test   rax,rax
   1806ef675:	74 2e                	je     0x1806ef6a5
   1806ef677:	80 38 00             	cmp    BYTE PTR [rax],0x0
   1806ef67a:	74 29                	je     0x1806ef6a5
   1806ef67c:	49 8b 0e             	mov    rcx,QWORD PTR [r14]
   1806ef67f:	4c 8d 05 ca 0e 43 02 	lea    r8,[rip+0x2430eca]        # 0x182b20550
   1806ef686:	48 85 c9             	test   rcx,rcx
   1806ef689:	48 89 44 24 20       	mov    QWORD PTR [rsp+0x20],rax
   1806ef68e:	4c 8b cb             	mov    r9,rbx
   1806ef691:	ba 01 00 00 00       	mov    edx,0x1
   1806ef696:	4c 0f 45 c9          	cmovne r9,rcx
   1806ef69a:	48 8b 4e 38          	mov    rcx,QWORD PTR [rsi+0x38]
   1806ef69e:	e8 cd 2b f3 ff       	call   0x180622270
   1806ef6a3:	eb 22                	jmp    0x1806ef6c7
   1806ef6a5:	49 8b 06             	mov    rax,QWORD PTR [r14]
   1806ef6a8:	4c 8d 05 b9 0e 43 02 	lea    r8,[rip+0x2430eb9]        # 0x182b20568
   1806ef6af:	48 8b 4e 38          	mov    rcx,QWORD PTR [rsi+0x38]
   1806ef6b3:	48 85 c0             	test   rax,rax
   1806ef6b6:	4c 8b cb             	mov    r9,rbx
   1806ef6b9:	ba 01 00 00 00       	mov    edx,0x1
   1806ef6be:	4c 0f 45 c8          	cmovne r9,rax
   1806ef6c2:	e8 a9 2b f3 ff       	call   0x180622270
   1806ef6c7:	48 8b 4e 38          	mov    rcx,QWORD PTR [rsi+0x38]
   1806ef6cb:	e8 60 8c 4b 01       	call   0x181ba8330
   1806ef6d0:	48 8b c8             	mov    rcx,rax
   1806ef6d3:	48 8b 10             	mov    rdx,QWORD PTR [rax]
   1806ef6d6:	ff 92 d0 00 00 00    	call   QWORD PTR [rdx+0xd0]
   1806ef6dc:	3c 02                	cmp    al,0x2
   1806ef6de:	75 3c                	jne    0x1806ef71c
   1806ef6e0:	48 8b 4e 38          	mov    rcx,QWORD PTR [rsi+0x38]
   1806ef6e4:	e8 27 84 4b 01       	call   0x181ba7b10
   1806ef6e9:	48 8b f8             	mov    rdi,rax
   1806ef6ec:	4d 85 f6             	test   r14,r14
   1806ef6ef:	74 0a                	je     0x1806ef6fb
   1806ef6f1:	49 8b 0e             	mov    rcx,QWORD PTR [r14]
   1806ef6f4:	48 85 c9             	test   rcx,rcx
   1806ef6f7:	48 0f 45 d9          	cmovne rbx,rcx
   1806ef6fb:	48 8b cb             	mov    rcx,rbx
   1806ef6fe:	ff 15 dc 3b 2b 02    	call   QWORD PTR [rip+0x22b3bdc]        # 0x1829a32e0
   1806ef704:	48 8d 94 24 80 00 00 	lea    rdx,[rsp+0x80]
   1806ef70b:	00 
   1806ef70c:	48 8b cf             	mov    rcx,rdi
   1806ef70f:	48 89 84 24 80 00 00 	mov    QWORD PTR [rsp+0x80],rax
   1806ef716:	00 
   1806ef717:	e8 34 30 f2 ff       	call   0x180612750
   1806ef71c:	48 8b 4e 38          	mov    rcx,QWORD PTR [rsi+0x38]
   1806ef720:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   1806ef723:	ff 90 28 0c 00 00    	call   QWORD PTR [rax+0xc28]
   1806ef729:	48 8b 4e 38          	mov    rcx,QWORD PTR [rsi+0x38]
   1806ef72d:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   1806ef730:	ff 90 30 0c 00 00    	call   QWORD PTR [rax+0xc30]
   1806ef736:	48 8b 05 f3 30 54 03 	mov    rax,QWORD PTR [rip+0x35430f3]        # 0x183c32830
   1806ef73d:	80 78 58 00          	cmp    BYTE PTR [rax+0x58],0x0
   1806ef741:	75 64                	jne    0x1806ef7a7
   1806ef743:	48 8b 4e 38          	mov    rcx,QWORD PTR [rsi+0x38]
   1806ef747:	80 b9 31 0d 00 00 00 	cmp    BYTE PTR [rcx+0xd31],0x0
   1806ef74e:	75 09                	jne    0x1806ef759
   1806ef750:	80 b9 32 0d 00 00 00 	cmp    BYTE PTR [rcx+0xd32],0x0
   1806ef757:	74 09                	je     0x1806ef762
   1806ef759:	80 b9 48 0d 00 00 00 	cmp    BYTE PTR [rcx+0xd48],0x0
   1806ef760:	74 45                	je     0x1806ef7a7
   1806ef762:	0f 57 c0             	xorps  xmm0,xmm0
   1806ef765:	4c 8d 44 24 30       	lea    r8,[rsp+0x30]
   1806ef76a:	b8 ff ff 00 00       	mov    eax,0xffff
   1806ef76f:	33 d2                	xor    edx,edx
   1806ef771:	0f 11 44 24 30       	movups XMMWORD PTR [rsp+0x30],xmm0
   1806ef776:	66 89 44 24 50       	mov    WORD PTR [rsp+0x50],ax
   1806ef77b:	0f 11 44 24 40       	movups XMMWORD PTR [rsp+0x40],xmm0
   1806ef780:	e8 0b f0 ee ff       	call   0x1805de790
   1806ef785:	48 8b 05 b4 30 54 03 	mov    rax,QWORD PTR [rip+0x35430b4]        # 0x183c32840
   1806ef78c:	48 8d 54 24 30       	lea    rdx,[rsp+0x30]
   1806ef791:	48 8b 4e 38          	mov    rcx,QWORD PTR [rsi+0x38]
   1806ef795:	80 78 58 00          	cmp    BYTE PTR [rax+0x58],0x0
   1806ef799:	74 07                	je     0x1806ef7a2
   1806ef79b:	e8 10 a5 f1 ff       	call   0x180609cb0
   1806ef7a0:	eb 05                	jmp    0x1806ef7a7
   1806ef7a2:	e8 89 a0 f1 ff       	call   0x180609830
   1806ef7a7:	48 83 bc 24 88 00 00 	cmp    QWORD PTR [rsp+0x88],0x0
   1806ef7ae:	00 00 
   1806ef7b0:	74 0e                	je     0x1806ef7c0
   1806ef7b2:	48 8d 8c 24 88 00 00 	lea    rcx,[rsp+0x88]
   1806ef7b9:	00 
   1806ef7ba:	ff 15 28 3b 2b 02    	call   QWORD PTR [rip+0x22b3b28]        # 0x1829a32e8
   1806ef7c0:	48 8b 9c 24 90 00 00 	mov    rbx,QWORD PTR [rsp+0x90]
   1806ef7c7:	00 
   1806ef7c8:	48 83 c4 60          	add    rsp,0x60
   1806ef7cc:	41 5e                	pop    r14
   1806ef7ce:	5f                   	pop    rdi
   1806ef7cf:	5e                   	pop    rsi
   1806ef7d0:	c3                   	ret
