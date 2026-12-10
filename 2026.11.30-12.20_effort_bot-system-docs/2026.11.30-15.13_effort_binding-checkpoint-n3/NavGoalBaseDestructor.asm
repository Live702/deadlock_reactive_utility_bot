
bot-6883/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

00000001805dc650 <.text+0x5db650>:
   1805dc650:	48 89 5c 24 08       	mov    QWORD PTR [rsp+0x8],rbx
   1805dc655:	57                   	push   rdi
   1805dc656:	48 83 ec 20          	sub    rsp,0x20
   1805dc65a:	8b 81 1c 04 00 00    	mov    eax,DWORD PTR [rcx+0x41c]
   1805dc660:	33 ff                	xor    edi,edi
   1805dc662:	89 b9 08 04 00 00    	mov    DWORD PTR [rcx+0x408],edi
   1805dc668:	48 8b d9             	mov    rbx,rcx
   1805dc66b:	a9 00 00 00 c0       	test   eax,0xc0000000
   1805dc670:	75 5f                	jne    0x1805dc6d1
   1805dc672:	48 8b 91 10 04 00 00 	mov    rdx,QWORD PTR [rcx+0x410]
   1805dc679:	48 85 d2             	test   rdx,rdx
   1805dc67c:	74 1d                	je     0x1805dc69b
   1805dc67e:	48 8b 05 93 ae 3e 02 	mov    rax,QWORD PTR [rip+0x23eae93]        # 0x1829c7518
   1805dc685:	48 8b 08             	mov    rcx,QWORD PTR [rax]
   1805dc688:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   1805dc68b:	ff 50 18             	call   QWORD PTR [rax+0x18]
   1805dc68e:	48 89 bb 10 04 00 00 	mov    QWORD PTR [rbx+0x410],rdi
   1805dc695:	8b 83 1c 04 00 00    	mov    eax,DWORD PTR [rbx+0x41c]
   1805dc69b:	89 bb 18 04 00 00    	mov    DWORD PTR [rbx+0x418],edi
   1805dc6a1:	a9 00 00 00 c0       	test   eax,0xc0000000
   1805dc6a6:	75 29                	jne    0x1805dc6d1
   1805dc6a8:	48 8b 93 10 04 00 00 	mov    rdx,QWORD PTR [rbx+0x410]
   1805dc6af:	48 85 d2             	test   rdx,rdx
   1805dc6b2:	74 17                	je     0x1805dc6cb
   1805dc6b4:	48 8b 05 5d ae 3e 02 	mov    rax,QWORD PTR [rip+0x23eae5d]        # 0x1829c7518
   1805dc6bb:	48 8b 08             	mov    rcx,QWORD PTR [rax]
   1805dc6be:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   1805dc6c1:	ff 50 18             	call   QWORD PTR [rax+0x18]
   1805dc6c4:	48 89 bb 10 04 00 00 	mov    QWORD PTR [rbx+0x410],rdi
   1805dc6cb:	89 bb 18 04 00 00    	mov    DWORD PTR [rbx+0x418],edi
   1805dc6d1:	48 8d 8b 68 02 00 00 	lea    rcx,[rbx+0x268]
   1805dc6d8:	e8 b3 28 0a 00       	call   0x18067ef90
   1805dc6dd:	48 8b cb             	mov    rcx,rbx
   1805dc6e0:	48 8b 5c 24 30       	mov    rbx,QWORD PTR [rsp+0x30]
   1805dc6e5:	48 83 c4 20          	add    rsp,0x20
   1805dc6e9:	5f                   	pop    rdi
   1805dc6ea:	e9 91 28 0a 00       	jmp    0x18067ef80
