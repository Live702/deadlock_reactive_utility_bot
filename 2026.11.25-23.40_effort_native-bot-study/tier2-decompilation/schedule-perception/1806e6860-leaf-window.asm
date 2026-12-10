
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

00000001806e6860 <.text+0x6e5860>:
   1806e6860:	48 89 5c 24 08       	mov    QWORD PTR [rsp+0x8],rbx
   1806e6865:	57                   	push   rdi
   1806e6866:	48 83 ec 20          	sub    rsp,0x20
   1806e686a:	8b fa                	mov    edi,edx
   1806e686c:	48 8b d9             	mov    rbx,rcx
   1806e686f:	e8 6c fd ff ff       	call   0x1806e65e0
   1806e6874:	40 f6 c7 01          	test   dil,0x1
   1806e6878:	74 34                	je     0x1806e68ae
   1806e687a:	40 f6 c7 04          	test   dil,0x4
   1806e687e:	75 21                	jne    0x1806e68a1
   1806e6880:	48 8b 05 91 cc 2b 02 	mov    rax,QWORD PTR [rip+0x22bcc91]        # 0x1829a3518
   1806e6887:	48 8b d3             	mov    rdx,rbx
   1806e688a:	48 8b 08             	mov    rcx,QWORD PTR [rax]
   1806e688d:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   1806e6890:	ff 50 18             	call   QWORD PTR [rax+0x18]
   1806e6893:	48 8b c3             	mov    rax,rbx
   1806e6896:	48 8b 5c 24 30       	mov    rbx,QWORD PTR [rsp+0x30]
   1806e689b:	48 83 c4 20          	add    rsp,0x20
   1806e689f:	5f                   	pop    rdi
   1806e68a0:	c3                   	ret
   1806e68a1:	ba 00 01 00 00       	mov    edx,0x100
   1806e68a6:	48 8b cb             	mov    rcx,rbx
   1806e68a9:	e8 f2 7b bd ff       	call   0x1802be4a0
   1806e68ae:	48 8b c3             	mov    rax,rbx
   1806e68b1:	48 8b 5c 24 30       	mov    rbx,QWORD PTR [rsp+0x30]
   1806e68b6:	48 83 c4 20          	add    rsp,0x20
   1806e68ba:	5f                   	pop    rdi
   1806e68bb:	c3                   	ret
   1806e68bc:	cc                   	int3
   1806e68bd:	cc                   	int3
   1806e68be:	cc                   	int3
   1806e68bf:	cc                   	int3
   1806e68c0:	48 89 5c 24 08       	mov    QWORD PTR [rsp+0x8],rbx
   1806e68c5:	57                   	push   rdi
   1806e68c6:	48 83 ec 20          	sub    rsp,0x20
   1806e68ca:	8b da                	mov    ebx,edx
   1806e68cc:	48 8b f9             	mov    rdi,rcx
   1806e68cf:	e8 dc 7f 65 01       	call   0x181d3e8b0
   1806e68d4:	f6 c3 01             	test   bl,0x1
   1806e68d7:	74 0d                	je     0x1806e68e6
   1806e68d9:	ba c8 04 00 00       	mov    edx,0x4c8
   1806e68de:	48 8b cf             	mov    rcx,rdi
   1806e68e1:	e8 2a 27 99 01       	call   0x182079010
   1806e68e6:	48 8b 5c 24 30       	mov    rbx,QWORD PTR [rsp+0x30]
   1806e68eb:	48 8b c7             	mov    rax,rdi
   1806e68ee:	48 83 c4 20          	add    rsp,0x20
   1806e68f2:	5f                   	pop    rdi
   1806e68f3:	c3                   	ret
   1806e68f4:	cc                   	int3
   1806e68f5:	cc                   	int3
   1806e68f6:	cc                   	int3
   1806e68f7:	cc                   	int3
   1806e68f8:	cc                   	int3
   1806e68f9:	cc                   	int3
   1806e68fa:	cc                   	int3
   1806e68fb:	cc                   	int3
   1806e68fc:	cc                   	int3
   1806e68fd:	cc                   	int3
   1806e68fe:	cc                   	int3
   1806e68ff:	cc                   	int3
   1806e6900:	48 89 5c 24 08       	mov    QWORD PTR [rsp+0x8],rbx
   1806e6905:	57                   	push   rdi
   1806e6906:	48 83 ec 20          	sub    rsp,0x20
   1806e690a:	8b da                	mov    ebx,edx
   1806e690c:	48 8b f9             	mov    rdi,rcx
   1806e690f:	e8 9c 7f 65 01       	call   0x181d3e8b0
   1806e6914:	f6 c3 01             	test   bl,0x1
   1806e6917:	74 0d                	je     0x1806e6926
   1806e6919:	ba d0 04 00 00       	mov    edx,0x4d0
   1806e691e:	48 8b cf             	mov    rcx,rdi
   1806e6921:	e8 ea 26 99 01       	call   0x182079010
   1806e6926:	48 8b 5c 24 30       	mov    rbx,QWORD PTR [rsp+0x30]
   1806e692b:	48 8b c7             	mov    rax,rdi
   1806e692e:	48 83 c4 20          	add    rsp,0x20
   1806e6932:	5f                   	pop    rdi
   1806e6933:	c3                   	ret
   1806e6934:	cc                   	int3
   1806e6935:	cc                   	int3
   1806e6936:	cc                   	int3
   1806e6937:	cc                   	int3
   1806e6938:	cc                   	int3
   1806e6939:	cc                   	int3
   1806e693a:	cc                   	int3
   1806e693b:	cc                   	int3
   1806e693c:	cc                   	int3
   1806e693d:	cc                   	int3
   1806e693e:	cc                   	int3
   1806e693f:	cc                   	int3
   1806e6940:	48 89 5c 24 08       	mov    QWORD PTR [rsp+0x8],rbx
   1806e6945:	57                   	push   rdi
   1806e6946:	48 83 ec 20          	sub    rsp,0x20
   1806e694a:	8b da                	mov    ebx,edx
   1806e694c:	48 8b f9             	mov    rdi,rcx
   1806e694f:	e8 5c 7f 65 01       	call   0x181d3e8b0
   1806e6954:	f6 c3 01             	test   bl,0x1
   1806e6957:	74 0d                	je     0x1806e6966
   1806e6959:	ba d0 04 00 00       	mov    edx,0x4d0
   1806e695e:	48 8b cf             	mov    rcx,rdi
   1806e6961:	e8 aa 26 99 01       	call   0x182079010
   1806e6966:	48 8b 5c 24 30       	mov    rbx,QWORD PTR [rsp+0x30]
   1806e696b:	48 8b c7             	mov    rax,rdi
   1806e696e:	48 83 c4 20          	add    rsp,0x20
   1806e6972:	5f                   	pop    rdi
   1806e6973:	c3                   	ret
   1806e6974:	cc                   	int3
   1806e6975:	cc                   	int3
   1806e6976:	cc                   	int3
   1806e6977:	cc                   	int3
   1806e6978:	cc                   	int3
   1806e6979:	cc                   	int3
   1806e697a:	cc                   	int3
   1806e697b:	cc                   	int3
   1806e697c:	cc                   	int3
   1806e697d:	cc                   	int3
   1806e697e:	cc                   	int3
   1806e697f:	cc                   	int3
   1806e6980:	48 89 5c 24 08       	mov    QWORD PTR [rsp+0x8],rbx
   1806e6985:	48 89 74 24 10       	mov    QWORD PTR [rsp+0x10],rsi
   1806e698a:	57                   	push   rdi
   1806e698b:	48 83 ec 20          	sub    rsp,0x20
   1806e698f:	8b 41 5c             	mov    eax,DWORD PTR [rcx+0x5c]
   1806e6992:	33 f6                	xor    esi,esi
   1806e6994:	89 71 48             	mov    DWORD PTR [rcx+0x48],esi
   1806e6997:	8b fa                	mov    edi,edx
   1806e6999:	48 8b d9             	mov    rbx,rcx
   1806e699c:	a9 00 00 00 c0       	test   eax,0xc0000000
   1806e69a1:	75 4a                	jne    0x1806e69ed
   1806e69a3:	48 8b 51 50          	mov    rdx,QWORD PTR [rcx+0x50]
   1806e69a7:	48 85 d2             	test   rdx,rdx
   1806e69aa:	74 17                	je     0x1806e69c3
   1806e69ac:	48 8b 05 65 cb 2b 02 	mov    rax,QWORD PTR [rip+0x22bcb65]        # 0x1829a3518
   1806e69b3:	48 8b 08             	mov    rcx,QWORD PTR [rax]
   1806e69b6:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   1806e69b9:	ff 50 18             	call   QWORD PTR [rax+0x18]
   1806e69bc:	48 89 73 50          	mov    QWORD PTR [rbx+0x50],rsi
   1806e69c0:	8b 43 5c             	mov    eax,DWORD PTR [rbx+0x5c]
   1806e69c3:	89 73 58             	mov    DWORD PTR [rbx+0x58],esi
   1806e69c6:	a9 00 00 00 c0       	test   eax,0xc0000000
   1806e69cb:	75 20                	jne    0x1806e69ed
   1806e69cd:	48 8b 53 50          	mov    rdx,QWORD PTR [rbx+0x50]
   1806e69d1:	48 85 d2             	test   rdx,rdx
   1806e69d4:	74 14                	je     0x1806e69ea
   1806e69d6:	48 8b 05 3b cb 2b 02 	mov    rax,QWORD PTR [rip+0x22bcb3b]        # 0x1829a3518
   1806e69dd:	48 8b 08             	mov    rcx,QWORD PTR [rax]
   1806e69e0:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   1806e69e3:	ff 50 18             	call   QWORD PTR [rax+0x18]
   1806e69e6:	48 89 73 50          	mov    QWORD PTR [rbx+0x50],rsi
   1806e69ea:	89 73 58             	mov    DWORD PTR [rbx+0x58],esi
   1806e69ed:	48 8d 4b 28          	lea    rcx,[rbx+0x28]
   1806e69f1:	e8 1a f9 ff ff       	call   0x1806e6310
   1806e69f6:	48 8b cb             	mov    rcx,rbx
   1806e69f9:	e8 d2 58 89 00       	call   0x180f7c2d0
   1806e69fe:	40                   	rex
   1806e69ff:	f6                   	.byte 0xf6
