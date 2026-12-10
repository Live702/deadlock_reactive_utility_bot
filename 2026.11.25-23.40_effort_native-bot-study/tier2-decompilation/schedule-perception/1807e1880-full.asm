
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

00000001807e1880 <.text+0x7e0880>:
   1807e1880:	48 89 74 24 20       	mov    QWORD PTR [rsp+0x20],rsi
   1807e1885:	57                   	push   rdi
   1807e1886:	48 83 ec 30          	sub    rsp,0x30
   1807e188a:	48 8b 05 6f 25 04 03 	mov    rax,QWORD PTR [rip+0x304256f]        # 0x183823e00
   1807e1891:	48 8b f9             	mov    rdi,rcx
   1807e1894:	33 c9                	xor    ecx,ecx
   1807e1896:	be ff 00 00 00       	mov    esi,0xff
   1807e189b:	89 4c 24 48          	mov    DWORD PTR [rsp+0x48],ecx
   1807e189f:	8b 50 10             	mov    edx,DWORD PTR [rax+0x10]
   1807e18a2:	85 d2                	test   edx,edx
   1807e18a4:	7e 2c                	jle    0x1807e18d2
   1807e18a6:	e8 35 9a 53 01       	call   0x181d1b2e0
   1807e18ab:	48 85 c0             	test   rax,rax
   1807e18ae:	74 1e                	je     0x1807e18ce
   1807e18b0:	48 8b c8             	mov    rcx,rax
   1807e18b3:	e8 98 1d 35 00       	call   0x180b33650
   1807e18b8:	48 85 c0             	test   rax,rax
   1807e18bb:	74 11                	je     0x1807e18ce
   1807e18bd:	48 8b d0             	mov    rdx,rax
   1807e18c0:	48 8d 4c 24 4c       	lea    rcx,[rsp+0x4c]
   1807e18c5:	e8 d6 25 50 01       	call   0x181ce3ea0
   1807e18ca:	84 c0                	test   al,al
   1807e18cc:	75 2b                	jne    0x1807e18f9
   1807e18ce:	8b 4c 24 48          	mov    ecx,DWORD PTR [rsp+0x48]
   1807e18d2:	4c 8b 05 27 25 04 03 	mov    r8,QWORD PTR [rip+0x3042527]        # 0x183823e00
   1807e18d9:	41 3b 48 10          	cmp    ecx,DWORD PTR [r8+0x10]
   1807e18dd:	74 1a                	je     0x1807e18f9
   1807e18df:	b8 01 00 00 00       	mov    eax,0x1
   1807e18e4:	0f 4c c6             	cmovl  eax,esi
   1807e18e7:	84 c0                	test   al,al
   1807e18e9:	79 0e                	jns    0x1807e18f9
   1807e18eb:	ff c1                	inc    ecx
   1807e18ed:	89 4c 24 48          	mov    DWORD PTR [rsp+0x48],ecx
   1807e18f1:	41 3b 48 10          	cmp    ecx,DWORD PTR [r8+0x10]
   1807e18f5:	7d db                	jge    0x1807e18d2
   1807e18f7:	eb ad                	jmp    0x1807e18a6
   1807e18f9:	48 8b 0d 00 25 04 03 	mov    rcx,QWORD PTR [rip+0x3042500]        # 0x183823e00
   1807e1900:	8b 41 10             	mov    eax,DWORD PTR [rcx+0x10]
   1807e1903:	89 44 24 50          	mov    DWORD PTR [rsp+0x50],eax
   1807e1907:	3b 41 10             	cmp    eax,DWORD PTR [rcx+0x10]
   1807e190a:	7d 34                	jge    0x1807e1940
   1807e190c:	8b c8                	mov    ecx,eax
   1807e190e:	e8 cd 99 53 01       	call   0x181d1b2e0
   1807e1913:	48 85 c0             	test   rax,rax
   1807e1916:	74 1e                	je     0x1807e1936
   1807e1918:	48 8b c8             	mov    rcx,rax
   1807e191b:	e8 30 1d 35 00       	call   0x180b33650
   1807e1920:	48 85 c0             	test   rax,rax
   1807e1923:	74 11                	je     0x1807e1936
   1807e1925:	48 8b d0             	mov    rdx,rax
   1807e1928:	48 8d 4c 24 54       	lea    rcx,[rsp+0x54]
   1807e192d:	e8 6e 25 50 01       	call   0x181ce3ea0
   1807e1932:	84 c0                	test   al,al
   1807e1934:	75 2f                	jne    0x1807e1965
   1807e1936:	8b 44 24 50          	mov    eax,DWORD PTR [rsp+0x50]
   1807e193a:	66 0f 1f 44 00 00    	nop    WORD PTR [rax+rax*1+0x0]
   1807e1940:	4c 8b 05 b9 24 04 03 	mov    r8,QWORD PTR [rip+0x30424b9]        # 0x183823e00
   1807e1947:	41 3b 40 10          	cmp    eax,DWORD PTR [r8+0x10]
   1807e194b:	74 1c                	je     0x1807e1969
   1807e194d:	b9 01 00 00 00       	mov    ecx,0x1
   1807e1952:	0f 4c ce             	cmovl  ecx,esi
   1807e1955:	84 c9                	test   cl,cl
   1807e1957:	79 10                	jns    0x1807e1969
   1807e1959:	ff c0                	inc    eax
   1807e195b:	89 44 24 50          	mov    DWORD PTR [rsp+0x50],eax
   1807e195f:	41 3b 40 10          	cmp    eax,DWORD PTR [r8+0x10]
   1807e1963:	eb a5                	jmp    0x1807e190a
   1807e1965:	8b 44 24 50          	mov    eax,DWORD PTR [rsp+0x50]
   1807e1969:	8b 4c 24 48          	mov    ecx,DWORD PTR [rsp+0x48]
   1807e196d:	48 89 5c 24 40       	mov    QWORD PTR [rsp+0x40],rbx
   1807e1972:	3b c8                	cmp    ecx,eax
   1807e1974:	0f 84 c2 00 00 00    	je     0x1807e1a3c
   1807e197a:	e8 61 99 53 01       	call   0x181d1b2e0
   1807e197f:	48 85 c0             	test   rax,rax
   1807e1982:	74 1c                	je     0x1807e19a0
   1807e1984:	48 8b c8             	mov    rcx,rax
   1807e1987:	e8 c4 1c 35 00       	call   0x180b33650
   1807e198c:	48 8b c8             	mov    rcx,rax
   1807e198f:	48 85 c0             	test   rax,rax
   1807e1992:	74 0e                	je     0x1807e19a2
   1807e1994:	48 83 b8 00 1f 00 00 	cmp    QWORD PTR [rax+0x1f00],0x0
   1807e199b:	00 
   1807e199c:	75 2b                	jne    0x1807e19c9
   1807e199e:	eb 02                	jmp    0x1807e19a2
   1807e19a0:	33 c9                	xor    ecx,ecx
   1807e19a2:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   1807e19a5:	48 8d 54 24 20       	lea    rdx,[rsp+0x20]
   1807e19aa:	48 8b 5f 18          	mov    rbx,QWORD PTR [rdi+0x18]
   1807e19ae:	ff 90 c8 05 00 00    	call   QWORD PTR [rax+0x5c8]
   1807e19b4:	41 b8 05 00 00 00    	mov    r8d,0x5
   1807e19ba:	48 8b d3             	mov    rdx,rbx
   1807e19bd:	48 8b c8             	mov    rcx,rax
   1807e19c0:	e8 3b 7e 45 00       	call   0x180c39800
   1807e19c5:	84 c0                	test   al,al
   1807e19c7:	75 61                	jne    0x1807e1a2a
   1807e19c9:	8b 4c 24 48          	mov    ecx,DWORD PTR [rsp+0x48]
   1807e19cd:	0f 1f 00             	nop    DWORD PTR [rax]
   1807e19d0:	4c 8b 05 29 24 04 03 	mov    r8,QWORD PTR [rip+0x3042429]        # 0x183823e00
   1807e19d7:	41 3b 48 10          	cmp    ecx,DWORD PTR [r8+0x10]
   1807e19db:	74 44                	je     0x1807e1a21
   1807e19dd:	b8 01 00 00 00       	mov    eax,0x1
   1807e19e2:	0f 4c c6             	cmovl  eax,esi
   1807e19e5:	84 c0                	test   al,al
   1807e19e7:	79 38                	jns    0x1807e1a21
   1807e19e9:	ff c1                	inc    ecx
   1807e19eb:	89 4c 24 48          	mov    DWORD PTR [rsp+0x48],ecx
   1807e19ef:	41 3b 48 10          	cmp    ecx,DWORD PTR [r8+0x10]
   1807e19f3:	7d db                	jge    0x1807e19d0
   1807e19f5:	e8 e6 98 53 01       	call   0x181d1b2e0
   1807e19fa:	48 85 c0             	test   rax,rax
   1807e19fd:	74 ca                	je     0x1807e19c9
   1807e19ff:	48 8b c8             	mov    rcx,rax
   1807e1a02:	e8 49 1c 35 00       	call   0x180b33650
   1807e1a07:	48 85 c0             	test   rax,rax
   1807e1a0a:	74 bd                	je     0x1807e19c9
   1807e1a0c:	48 8b d0             	mov    rdx,rax
   1807e1a0f:	48 8d 4c 24 4c       	lea    rcx,[rsp+0x4c]
   1807e1a14:	e8 87 24 50 01       	call   0x181ce3ea0
   1807e1a19:	84 c0                	test   al,al
   1807e1a1b:	74 ac                	je     0x1807e19c9
   1807e1a1d:	8b 4c 24 48          	mov    ecx,DWORD PTR [rsp+0x48]
   1807e1a21:	8b 44 24 50          	mov    eax,DWORD PTR [rsp+0x50]
   1807e1a25:	e9 48 ff ff ff       	jmp    0x1807e1972
   1807e1a2a:	b0 01                	mov    al,0x1
   1807e1a2c:	48 8b 5c 24 40       	mov    rbx,QWORD PTR [rsp+0x40]
   1807e1a31:	48 8b 74 24 58       	mov    rsi,QWORD PTR [rsp+0x58]
   1807e1a36:	48 83 c4 30          	add    rsp,0x30
   1807e1a3a:	5f                   	pop    rdi
   1807e1a3b:	c3                   	ret
   1807e1a3c:	48 8b 5c 24 40       	mov    rbx,QWORD PTR [rsp+0x40]
   1807e1a41:	32 c0                	xor    al,al
   1807e1a43:	48 8b 74 24 58       	mov    rsi,QWORD PTR [rsp+0x58]
   1807e1a48:	48 83 c4 30          	add    rsp,0x30
   1807e1a4c:	5f                   	pop    rdi
   1807e1a4d:	c3                   	ret
