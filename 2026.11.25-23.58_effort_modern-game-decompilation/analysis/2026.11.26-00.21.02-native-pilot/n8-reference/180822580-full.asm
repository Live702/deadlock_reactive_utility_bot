
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180822580 <.text+0x821580>:
   180822580:	48 8b c4             	mov    rax,rsp
   180822583:	48 89 58 08          	mov    QWORD PTR [rax+0x8],rbx
   180822587:	48 89 68 10          	mov    QWORD PTR [rax+0x10],rbp
   18082258b:	48 89 70 18          	mov    QWORD PTR [rax+0x18],rsi
   18082258f:	57                   	push   rdi
   180822590:	48 81 ec 90 00 00 00 	sub    rsp,0x90
   180822597:	0f 29 70 e8          	movaps XMMWORD PTR [rax-0x18],xmm6
   18082259b:	48 8d 2d 1e 1b 33 02 	lea    rbp,[rip+0x2331b1e]        # 0x182b540c0
   1808225a2:	48 8b 05 5f e2 af 03 	mov    rax,QWORD PTR [rip+0x3afe25f]        # 0x184320808
   1808225a9:	48 8b f9             	mov    rdi,rcx
   1808225ac:	33 f6                	xor    esi,esi
   1808225ae:	0f 28 f1             	movaps xmm6,xmm1
   1808225b1:	8b 88 fc 00 00 00    	mov    ecx,DWORD PTR [rax+0xfc]
   1808225b7:	83 f9 06             	cmp    ecx,0x6
   1808225ba:	75 3b                	jne    0x1808225f7
   1808225bc:	48 8b 87 70 18 00 00 	mov    rax,QWORD PTR [rdi+0x1870]
   1808225c3:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
   1808225c7:	80 ba 48 03 00 00 02 	cmp    BYTE PTR [rdx+0x348],0x2
   1808225ce:	75 15                	jne    0x1808225e5
   1808225d0:	f3 0f 10 05 94 24 2f 	movss  xmm0,DWORD PTR [rip+0x22f2494]        # 0x182b14a6c
   1808225d7:	02 
   1808225d8:	f3 0f 11 87 ac 17 00 	movss  DWORD PTR [rdi+0x17ac],xmm0
   1808225df:	00 
   1808225e0:	e9 8c 00 00 00       	jmp    0x180822671
   1808225e5:	f3 0f 10 05 3b 7b 33 	movss  xmm0,DWORD PTR [rip+0x2337b3b]        # 0x182b5a128
   1808225ec:	02 
   1808225ed:	f3 0f 11 87 ac 17 00 	movss  DWORD PTR [rdi+0x17ac],xmm0
   1808225f4:	00 
   1808225f5:	eb 7a                	jmp    0x180822671
   1808225f7:	83 f9 07             	cmp    ecx,0x7
   1808225fa:	75 75                	jne    0x180822671
   1808225fc:	48 8d 05 4d 1b 33 02 	lea    rax,[rip+0x2331b4d]        # 0x182b54150
   180822603:	48 c7 44 24 48 c9 01 	mov    QWORD PTR [rsp+0x48],0x1c9
   18082260a:	00 00 
   18082260c:	48 89 44 24 50       	mov    QWORD PTR [rsp+0x50],rax
   180822611:	4c 8d 44 24 60       	lea    r8,[rsp+0x60]
   180822616:	f2 0f 10 4c 24 50    	movsd  xmm1,QWORD PTR [rsp+0x50]
   18082261c:	48 8d 15 05 0f ee 02 	lea    rdx,[rip+0x2ee0f05]        # 0x183703528
   180822623:	48 89 6c 24 40       	mov    QWORD PTR [rsp+0x40],rbp
   180822628:	48 8d 0d 31 1b 33 02 	lea    rcx,[rip+0x2331b31]        # 0x182b54160
   18082262f:	0f 10 44 24 40       	movups xmm0,XMMWORD PTR [rsp+0x40]
   180822634:	f2 0f 11 4c 24 70    	movsd  QWORD PTR [rsp+0x70],xmm1
   18082263a:	0f 29 44 24 60       	movaps XMMWORD PTR [rsp+0x60],xmm0
   18082263f:	ff 15 cb 0b 18 02    	call   QWORD PTR [rip+0x2180bcb]        # 0x1829a3210
   180822645:	48 8b cf             	mov    rcx,rdi
   180822648:	48 8b d8             	mov    rbx,rax
   18082264b:	e8 50 ce 00 00       	call   0x18082f4a0
   180822650:	0f 28 ce             	movaps xmm1,xmm6
   180822653:	48 8b cf             	mov    rcx,rdi
   180822656:	e8 f5 9d 02 00       	call   0x18084c450
   18082265b:	48 8b cf             	mov    rcx,rdi
   18082265e:	e8 ed d3 00 00       	call   0x18082fa50
   180822663:	48 8b 07             	mov    rax,QWORD PTR [rdi]
   180822666:	48 8b cf             	mov    rcx,rdi
   180822669:	ff 90 38 0f 00 00    	call   QWORD PTR [rax+0xf38]
   18082266f:	ff d3                	call   rbx
   180822671:	48 8d 05 28 1a 33 02 	lea    rax,[rip+0x2331a28]        # 0x182b540a0
   180822678:	48 c7 44 24 48 25 01 	mov    QWORD PTR [rsp+0x48],0x125
   18082267f:	00 00 
   180822681:	48 89 44 24 50       	mov    QWORD PTR [rsp+0x50],rax
   180822686:	4c 8d 44 24 60       	lea    r8,[rsp+0x60]
   18082268b:	f2 0f 10 4c 24 50    	movsd  xmm1,QWORD PTR [rsp+0x50]
   180822691:	48 8d 15 80 0e ee 02 	lea    rdx,[rip+0x2ee0e80]        # 0x183703518
   180822698:	48 89 6c 24 40       	mov    QWORD PTR [rsp+0x40],rbp
   18082269d:	48 8d 0d 7c 1a 33 02 	lea    rcx,[rip+0x2331a7c]        # 0x182b54120
   1808226a4:	0f 10 44 24 40       	movups xmm0,XMMWORD PTR [rsp+0x40]
   1808226a9:	f2 0f 11 4c 24 70    	movsd  QWORD PTR [rsp+0x70],xmm1
   1808226af:	0f 29 44 24 60       	movaps XMMWORD PTR [rsp+0x60],xmm0
   1808226b4:	ff 15 6e 0a 18 02    	call   QWORD PTR [rip+0x2180a6e]        # 0x1829a3128
   1808226ba:	48 8b cf             	mov    rcx,rdi
   1808226bd:	48 8b d8             	mov    rbx,rax
   1808226c0:	e8 bb d9 fb ff       	call   0x1807e0080
   1808226c5:	48 8b 87 68 18 00 00 	mov    rax,QWORD PTR [rdi+0x1868]
   1808226cc:	8b 88 38 0d 00 00    	mov    ecx,DWORD PTR [rax+0xd38]
   1808226d2:	83 f9 ff             	cmp    ecx,0xffffffff
   1808226d5:	0f 84 bf 00 00 00    	je     0x18082279a
   1808226db:	48 8b 15 6e 98 1a 03 	mov    rdx,QWORD PTR [rip+0x31a986e]        # 0x1839cbf50
   1808226e2:	48 85 d2             	test   rdx,rdx
   1808226e5:	0f 84 af 00 00 00    	je     0x18082279a
   1808226eb:	83 f9 fe             	cmp    ecx,0xfffffffe
   1808226ee:	74 30                	je     0x180822720
   1808226f0:	8b c1                	mov    eax,ecx
   1808226f2:	25 ff 7f 00 00       	and    eax,0x7fff
   1808226f7:	44 8b c0             	mov    r8d,eax
   1808226fa:	48 c1 e8 09          	shr    rax,0x9
   1808226fe:	4c 8b 0c c2          	mov    r9,QWORD PTR [rdx+rax*8]
   180822702:	4d 85 c9             	test   r9,r9
   180822705:	74 19                	je     0x180822720
   180822707:	41 81 e0 ff 01 00 00 	and    r8d,0x1ff
   18082270e:	49 6b c0 70          	imul   rax,r8,0x70
   180822712:	49 03 c1             	add    rax,r9
   180822715:	74 09                	je     0x180822720
   180822717:	39 48 10             	cmp    DWORD PTR [rax+0x10],ecx
   18082271a:	48 0f 45 c6          	cmovne rax,rsi
   18082271e:	eb 03                	jmp    0x180822723
   180822720:	48 8b c6             	mov    rax,rsi
   180822723:	48 85 c0             	test   rax,rax
   180822726:	74 72                	je     0x18082279a
   180822728:	48 39 30             	cmp    QWORD PTR [rax],rsi
   18082272b:	74 6d                	je     0x18082279a
   18082272d:	48 85 d2             	test   rdx,rdx
   180822730:	74 42                	je     0x180822774
   180822732:	83 f9 fe             	cmp    ecx,0xfffffffe
   180822735:	74 30                	je     0x180822767
   180822737:	8b c1                	mov    eax,ecx
   180822739:	25 ff 7f 00 00       	and    eax,0x7fff
   18082273e:	44 8b c0             	mov    r8d,eax
   180822741:	48 c1 e8 09          	shr    rax,0x9
   180822745:	4c 8b 0c c2          	mov    r9,QWORD PTR [rdx+rax*8]
   180822749:	4d 85 c9             	test   r9,r9
   18082274c:	74 19                	je     0x180822767
   18082274e:	41 81 e0 ff 01 00 00 	and    r8d,0x1ff
   180822755:	49 6b c0 70          	imul   rax,r8,0x70
   180822759:	49 03 c1             	add    rax,r9
   18082275c:	74 09                	je     0x180822767
   18082275e:	39 48 10             	cmp    DWORD PTR [rax+0x10],ecx
   180822761:	48 0f 45 c6          	cmovne rax,rsi
   180822765:	eb 03                	jmp    0x18082276a
   180822767:	48 8b c6             	mov    rax,rsi
   18082276a:	48 85 c0             	test   rax,rax
   18082276d:	74 05                	je     0x180822774
   18082276f:	48 8b 08             	mov    rcx,QWORD PTR [rax]
   180822772:	eb 03                	jmp    0x180822777
   180822774:	48 8b ce             	mov    rcx,rsi
   180822777:	f3 0f 10 05 8d 4c 1b 	movss  xmm0,DWORD PTR [rip+0x21b4c8d]        # 0x1829d740c
   18082277e:	02 
   18082277f:	48 8d 97 c0 17 00 00 	lea    rdx,[rdi+0x17c0]
   180822786:	45 33 c9             	xor    r9d,r9d
   180822789:	f3 0f 11 44 24 20    	movss  DWORD PTR [rsp+0x20],xmm0
   18082278f:	41 b8 01 00 00 00    	mov    r8d,0x1
   180822795:	e8 46 54 3a 01       	call   0x181bc7be0
   18082279a:	48 8b cf             	mov    rcx,rdi
   18082279d:	e8 7e 2f fc ff       	call   0x1807e5720
   1808227a2:	ff d3                	call   rbx
   1808227a4:	48 8b 05 f5 ff 43 03 	mov    rax,QWORD PTR [rip+0x343fff5]        # 0x183c627a0
   1808227ab:	40 38 70 58          	cmp    BYTE PTR [rax+0x58],sil
   1808227af:	74 45                	je     0x1808227f6
   1808227b1:	ba 00 00 02 00       	mov    edx,0x20000
   1808227b6:	48 8b cf             	mov    rcx,rdi
   1808227b9:	e8 92 e0 60 00       	call   0x180e30850
   1808227be:	48 8b cf             	mov    rcx,rdi
   1808227c1:	e8 ca a3 5f 00       	call   0x180e1cb90
   1808227c6:	f3 0f 10 05 36 4b 1b 	movss  xmm0,DWORD PTR [rip+0x21b4b36]        # 0x1829d7304
   1808227cd:	02 
   1808227ce:	48 8b c8             	mov    rcx,rax
   1808227d1:	f3 0f 10 0d a7 4b 1b 	movss  xmm1,DWORD PTR [rip+0x21b4ba7]        # 0x1829d7380
   1808227d8:	02 
   1808227d9:	45 33 c9             	xor    r9d,r9d
   1808227dc:	f3 0f 11 44 24 30    	movss  DWORD PTR [rsp+0x30],xmm0
   1808227e2:	41 b8 ff 00 00 00    	mov    r8d,0xff
   1808227e8:	c6 44 24 28 01       	mov    BYTE PTR [rsp+0x28],0x1
   1808227ed:	89 74 24 20          	mov    DWORD PTR [rsp+0x20],esi
   1808227f1:	e8 ba 89 59 01       	call   0x181dbb1b0
   1808227f6:	4c 8d 9c 24 90 00 00 	lea    r11,[rsp+0x90]
   1808227fd:	00 
   1808227fe:	49 8b 5b 10          	mov    rbx,QWORD PTR [r11+0x10]
   180822802:	49 8b 6b 18          	mov    rbp,QWORD PTR [r11+0x18]
   180822806:	49 8b 73 20          	mov    rsi,QWORD PTR [r11+0x20]
   18082280a:	41 0f 28 73 f0       	movaps xmm6,XMMWORD PTR [r11-0x10]
   18082280f:	49 8b e3             	mov    rsp,r11
   180822812:	5f                   	pop    rdi
   180822813:	c3                   	ret
