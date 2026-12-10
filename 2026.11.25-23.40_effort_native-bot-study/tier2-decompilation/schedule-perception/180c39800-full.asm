
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180c39800 <.text+0xc38800>:
   180c39800:	48 89 5c 24 08       	mov    QWORD PTR [rsp+0x8],rbx
   180c39805:	57                   	push   rdi
   180c39806:	48 83 ec 30          	sub    rsp,0x30
   180c3980a:	48 8b da             	mov    rbx,rdx
   180c3980d:	48 8b f9             	mov    rdi,rcx
   180c39810:	41 83 f8 07          	cmp    r8d,0x7
   180c39814:	0f 87 bd 00 00 00    	ja     0x180c398d7
   180c3981a:	49 63 c0             	movsxd rax,r8d
   180c3981d:	48 8d 0d dc 67 3c ff 	lea    rcx,[rip+0xffffffffff3c67dc]        # 0x180000000
   180c39824:	44 8b 84 81 e4 98 c3 	mov    r8d,DWORD PTR [rcx+rax*4+0xc398e4]
   180c3982b:	00 
   180c3982c:	4c 03 c1             	add    r8,rcx
   180c3982f:	41 ff e0             	jmp    r8
   180c39832:	45 33 c9             	xor    r9d,r9d
   180c39835:	f3 0f 10 15 17 db d9 	movss  xmm2,DWORD PTR [rip+0x1d9db17]        # 0x1829d7354
   180c3983c:	01 
   180c3983d:	48 8b cf             	mov    rcx,rdi
   180c39840:	48 8b 5c 24 40       	mov    rbx,QWORD PTR [rsp+0x40]
   180c39845:	48 83 c4 30          	add    rsp,0x30
   180c39849:	5f                   	pop    rdi
   180c3984a:	e9 c1 00 00 00       	jmp    0x180c39910
   180c3984f:	41 b1 01             	mov    r9b,0x1
   180c39852:	eb e1                	jmp    0x180c39835
   180c39854:	48 8b 02             	mov    rax,QWORD PTR [rdx]
   180c39857:	48 8b cb             	mov    rcx,rbx
   180c3985a:	48 8d 54 24 20       	lea    rdx,[rsp+0x20]
   180c3985f:	ff 90 c8 05 00 00    	call   QWORD PTR [rax+0x5c8]
   180c39865:	45 33 c9             	xor    r9d,r9d
   180c39868:	48 8b d0             	mov    rdx,rax
   180c3986b:	4c 8b c3             	mov    r8,rbx
   180c3986e:	48 8b cf             	mov    rcx,rdi
   180c39871:	e8 fa fd ff ff       	call   0x180c39670
   180c39876:	48 8b 5c 24 40       	mov    rbx,QWORD PTR [rsp+0x40]
   180c3987b:	48 83 c4 30          	add    rsp,0x30
   180c3987f:	5f                   	pop    rdi
   180c39880:	c3                   	ret
   180c39881:	48 8b 02             	mov    rax,QWORD PTR [rdx]
   180c39884:	48 8b cb             	mov    rcx,rbx
   180c39887:	48 8d 54 24 20       	lea    rdx,[rsp+0x20]
   180c3988c:	ff 90 c8 05 00 00    	call   QWORD PTR [rax+0x5c8]
   180c39892:	41 b1 01             	mov    r9b,0x1
   180c39895:	4c 8b c3             	mov    r8,rbx
   180c39898:	48 8b d0             	mov    rdx,rax
   180c3989b:	48 8b cf             	mov    rcx,rdi
   180c3989e:	e8 cd fd ff ff       	call   0x180c39670
   180c398a3:	48 8b 5c 24 40       	mov    rbx,QWORD PTR [rsp+0x40]
   180c398a8:	48 83 c4 30          	add    rsp,0x30
   180c398ac:	5f                   	pop    rdi
   180c398ad:	c3                   	ret
   180c398ae:	48 8b 02             	mov    rax,QWORD PTR [rdx]
   180c398b1:	48 8b cb             	mov    rcx,rbx
   180c398b4:	48 8d 54 24 20       	lea    rdx,[rsp+0x20]
   180c398b9:	ff 90 c8 02 00 00    	call   QWORD PTR [rax+0x2c8]
   180c398bf:	eb a4                	jmp    0x180c39865
   180c398c1:	48 8b 02             	mov    rax,QWORD PTR [rdx]
   180c398c4:	48 8b cb             	mov    rcx,rbx
   180c398c7:	48 8d 54 24 20       	lea    rdx,[rsp+0x20]
   180c398cc:	ff 90 c8 02 00 00    	call   QWORD PTR [rax+0x2c8]
   180c398d2:	41 b1 01             	mov    r9b,0x1
   180c398d5:	eb 91                	jmp    0x180c39868
   180c398d7:	48 8b 5c 24 40       	mov    rbx,QWORD PTR [rsp+0x40]
   180c398dc:	b0 01                	mov    al,0x1
   180c398de:	48 83 c4 30          	add    rsp,0x30
   180c398e2:	5f                   	pop    rdi
   180c398e3:	c3                   	ret
   180c398e4:	d7                   	xlat   BYTE PTR [rbx]
   180c398e5:	98                   	cwde
   180c398e6:	c3                   	ret
   180c398e7:	00 54 98 c3          	add    BYTE PTR [rax+rbx*4-0x3d],dl
   180c398eb:	00 81 98 c3 00 ae    	add    BYTE PTR [rcx-0x51ff3c68],al
   180c398f1:	98                   	cwde
   180c398f2:	c3                   	ret
   180c398f3:	00 c1                	add    cl,al
   180c398f5:	98                   	cwde
   180c398f6:	c3                   	ret
   180c398f7:	00 32                	add    BYTE PTR [rdx],dh
   180c398f9:	98                   	cwde
   180c398fa:	c3                   	ret
   180c398fb:	00 4f 98             	add    BYTE PTR [rdi-0x68],cl
   180c398fe:	c3                   	ret
   180c398ff:	00 d7                	add    bh,dl
   180c39901:	98                   	cwde
   180c39902:	c3                   	ret
	...
