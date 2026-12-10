
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180c39670 <.text+0xc38670>:
   180c39670:	48 89 5c 24 08       	mov    QWORD PTR [rsp+0x8],rbx
   180c39675:	48 89 74 24 10       	mov    QWORD PTR [rsp+0x10],rsi
   180c3967a:	48 89 7c 24 18       	mov    QWORD PTR [rsp+0x18],rdi
   180c3967f:	55                   	push   rbp
   180c39680:	41 56                	push   r14
   180c39682:	41 57                	push   r15
   180c39684:	48 8d 6c 24 80       	lea    rbp,[rsp-0x80]
   180c39689:	48 81 ec 80 01 00 00 	sub    rsp,0x180
   180c39690:	48 8b f1             	mov    rsi,rcx
   180c39693:	41 0f b6 d9          	movzx  ebx,r9b
   180c39697:	48 8d 4d c0          	lea    rcx,[rbp-0x40]
   180c3969b:	4d 8b f0             	mov    r14,r8
   180c3969e:	48 8b fa             	mov    rdi,rdx
   180c396a1:	e8 ca 5c 61 ff       	call   0x18024f370
   180c396a6:	45 33 ff             	xor    r15d,r15d
   180c396a9:	c7 45 04 00 00 00 07 	mov    DWORD PTR [rbp+0x4],0x7000000
   180c396b0:	48 8d 4d 90          	lea    rcx,[rbp-0x70]
   180c396b4:	4c 89 7d e0          	mov    QWORD PTR [rbp-0x20],r15
   180c396b8:	4c 89 7d e8          	mov    QWORD PTR [rbp-0x18],r15
   180c396bc:	4c 89 7d f0          	mov    QWORD PTR [rbp-0x10],r15
   180c396c0:	44 89 7d f8          	mov    DWORD PTR [rbp-0x8],r15d
   180c396c4:	44 89 7d 00          	mov    DWORD PTR [rbp+0x0],r15d
   180c396c8:	c7 45 fc ff ff ff ff 	mov    DWORD PTR [rbp-0x4],0xffffffff
   180c396cf:	48 c7 45 40 ff ff ff 	mov    QWORD PTR [rbp+0x40],0xffffffffffffffff
   180c396d6:	ff 
   180c396d7:	e8 d4 27 9d 01       	call   0x18260beb0
   180c396dc:	0f b6 44 24 79       	movzx  eax,BYTE PTR [rsp+0x79]
   180c396e1:	48 8d 55 50          	lea    rdx,[rbp+0x50]
   180c396e5:	f2 0f 10 15 c3 f5 d8 	movsd  xmm2,QWORD PTR [rip+0x1d8f5c3]        # 0x1829c8cb0
   180c396ec:	01 
   180c396ed:	24 c9                	and    al,0xc9
   180c396ef:	48 8b 0d 1a 69 bd 02 	mov    rcx,QWORD PTR [rip+0x2bd691a]        # 0x183810010
   180c396f6:	0c 49                	or     al,0x49
   180c396f8:	88 44 24 79          	mov    BYTE PTR [rsp+0x79],al
   180c396fc:	4c 8b cf             	mov    r9,rdi
   180c396ff:	48 8d 05 7a fd d8 01 	lea    rax,[rip+0x1d8fd7a]        # 0x1829c9480
   180c39706:	44 89 7c 24 3c       	mov    DWORD PTR [rsp+0x3c],r15d
   180c3970b:	48 89 44 24 40       	mov    QWORD PTR [rsp+0x40],rax
   180c39710:	4c 8b c6             	mov    r8,rsi
   180c39713:	48 b8 41 30 0c 00 00 	movabs rax,0x10000000c3041
   180c3971a:	00 01 00 
   180c3971d:	48 c7 44 24 60 ff ff 	mov    QWORD PTR [rsp+0x60],0xffffffffffffffff
   180c39724:	ff ff 
   180c39726:	48 89 44 24 48       	mov    QWORD PTR [rsp+0x48],rax
   180c3972b:	8b c3                	mov    eax,ebx
   180c3972d:	48 c1 e0 30          	shl    rax,0x30
   180c39731:	48 0d 00 00 0c 00    	or     rax,0xc0000
   180c39737:	48 c7 44 24 68 ff ff 	mov    QWORD PTR [rsp+0x68],0xffffffffffffffff
   180c3973e:	ff ff 
   180c39740:	48 89 44 24 50       	mov    QWORD PTR [rsp+0x50],rax
   180c39745:	8b 05 6d f5 d8 01    	mov    eax,DWORD PTR [rip+0x1d8f56d]        # 0x1829c8cb8
   180c3974b:	89 44 24 38          	mov    DWORD PTR [rsp+0x38],eax
   180c3974f:	48 8d 45 90          	lea    rax,[rbp-0x70]
   180c39753:	0f 10 4c 24 30       	movups xmm1,XMMWORD PTR [rsp+0x30]
   180c39758:	48 89 44 24 28       	mov    QWORD PTR [rsp+0x28],rax
   180c3975d:	48 8d 44 24 40       	lea    rax,[rsp+0x40]
   180c39762:	44 89 7c 24 70       	mov    DWORD PTR [rsp+0x70],r15d
   180c39767:	f2 0f 10 ca          	movsd  xmm1,xmm2
   180c3976b:	c7 44 24 74 ff ff 00 	mov    DWORD PTR [rsp+0x74],0xf00ffff
   180c39772:	0f 
   180c39773:	0f 11 4d 50          	movups XMMWORD PTR [rbp+0x50],xmm1
   180c39777:	c6 44 24 78 03       	mov    BYTE PTR [rsp+0x78],0x3
   180c3977c:	44 88 7d 80          	mov    BYTE PTR [rbp-0x80],r15b
   180c39780:	48 c7 44 24 58 40 00 	mov    QWORD PTR [rsp+0x58],0x40
   180c39787:	00 00 
   180c39789:	44 88 7d 78          	mov    BYTE PTR [rbp+0x78],r15b
   180c3978d:	48 89 44 24 20       	mov    QWORD PTR [rsp+0x20],rax
   180c39792:	e8 99 cc 04 01       	call   0x181c86430
   180c39797:	48 8b 4d 98          	mov    rcx,QWORD PTR [rbp-0x68]
   180c3979b:	49 3b ce             	cmp    rcx,r14
   180c3979e:	74 33                	je     0x180c397d3
   180c397a0:	f3 0f 10 45 3c       	movss  xmm0,DWORD PTR [rbp+0x3c]
   180c397a5:	0f 2e 05 a8 db d9 01 	ucomiss xmm0,DWORD PTR [rip+0x1d9dba8]        # 0x1829d7354
   180c397ac:	7a 02                	jp     0x180c397b0
   180c397ae:	74 23                	je     0x180c397d3
   180c397b0:	4d 85 f6             	test   r14,r14
   180c397b3:	74 1a                	je     0x180c397cf
   180c397b5:	48 85 c9             	test   rcx,rcx
   180c397b8:	74 15                	je     0x180c397cf
   180c397ba:	e8 11 4d 02 01       	call   0x181c5e4d0
   180c397bf:	49 8b ce             	mov    rcx,r14
   180c397c2:	0f b7 d8             	movzx  ebx,ax
   180c397c5:	e8 06 4d 02 01       	call   0x181c5e4d0
   180c397ca:	66 3b d8             	cmp    bx,ax
   180c397cd:	74 04                	je     0x180c397d3
   180c397cf:	32 c0                	xor    al,al
   180c397d1:	eb 02                	jmp    0x180c397d5
   180c397d3:	b0 01                	mov    al,0x1
   180c397d5:	4c 8d 9c 24 80 01 00 	lea    r11,[rsp+0x180]
   180c397dc:	00 
   180c397dd:	49 8b 5b 20          	mov    rbx,QWORD PTR [r11+0x20]
   180c397e1:	49 8b 73 28          	mov    rsi,QWORD PTR [r11+0x28]
   180c397e5:	49 8b 7b 30          	mov    rdi,QWORD PTR [r11+0x30]
   180c397e9:	49 8b e3             	mov    rsp,r11
   180c397ec:	41 5f                	pop    r15
   180c397ee:	41 5e                	pop    r14
   180c397f0:	5d                   	pop    rbp
   180c397f1:	c3                   	ret
