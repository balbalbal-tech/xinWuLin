
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000005e2136:
  5e2136:	55                   	push   rbp
  5e2137:	48 89 e5             	mov    rbp,rsp
  5e213a:	48 83 ec 20          	sub    rsp,0x20
  5e213e:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  5e2142:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  5e2145:	89 55 e0             	mov    DWORD PTR [rbp-0x20],edx
  5e2148:	48 8b 05 79 c3 8a 01 	mov    rax,QWORD PTR [rip+0x18ac379]        # 1e8e4c8
  5e214f:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  5e2156:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  5e2159:	89 d6                	mov    esi,edx
  5e215b:	48 89 c7             	mov    rdi,rax
  5e215e:	e8 cb 92 ed ff       	call   4bb42e
  5e2163:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  5e2167:	48 83 7d f0 00       	cmp    QWORD PTR [rbp-0x10],0x0
  5e216c:	74 06                	je     5e2174
  5e216e:	83 7d e0 00          	cmp    DWORD PTR [rbp-0x20],0x0
  5e2172:	7f 0a                	jg     5e217e
  5e2174:	b8 00 00 00 00       	mov    eax,0x0
  5e2179:	e9 aa 00 00 00       	jmp    5e2228
  5e217e:	c7 45 fc 00 00 00 00 	mov    DWORD PTR [rbp-0x4],0x0
  5e2185:	eb 66                	jmp    5e21ed
  5e2187:	8b 55 fc             	mov    edx,DWORD PTR [rbp-0x4]
  5e218a:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5e218e:	48 63 d2             	movsxd rdx,edx
  5e2191:	48 83 c2 1c          	add    rdx,0x1c
  5e2195:	8b 44 90 08          	mov    eax,DWORD PTR [rax+rdx*4+0x8]
  5e2199:	3b 45 e4             	cmp    eax,DWORD PTR [rbp-0x1c]
  5e219c:	75 4b                	jne    5e21e9
  5e219e:	8b 4d fc             	mov    ecx,DWORD PTR [rbp-0x4]
  5e21a1:	8b 55 fc             	mov    edx,DWORD PTR [rbp-0x4]
  5e21a4:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5e21a8:	48 63 d2             	movsxd rdx,edx
  5e21ab:	48 83 c2 20          	add    rdx,0x20
  5e21af:	8b 44 90 04          	mov    eax,DWORD PTR [rax+rdx*4+0x4]
  5e21b3:	89 c2                	mov    edx,eax
  5e21b5:	03 55 e0             	add    edx,DWORD PTR [rbp-0x20]
  5e21b8:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5e21bc:	48 63 c9             	movsxd rcx,ecx
  5e21bf:	48 83 c1 20          	add    rcx,0x20
  5e21c3:	89 54 88 04          	mov    DWORD PTR [rax+rcx*4+0x4],edx
  5e21c7:	8b 4d fc             	mov    ecx,DWORD PTR [rbp-0x4]
  5e21ca:	48 8b 05 f7 c2 8a 01 	mov    rax,QWORD PTR [rip+0x18ac2f7]        # 1e8e4c8
  5e21d1:	8b 50 1c             	mov    edx,DWORD PTR [rax+0x1c]
  5e21d4:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5e21d8:	48 63 c9             	movsxd rcx,ecx
  5e21db:	48 83 c1 24          	add    rcx,0x24
  5e21df:	89 14 88             	mov    DWORD PTR [rax+rcx*4],edx
  5e21e2:	b8 01 00 00 00       	mov    eax,0x1
  5e21e7:	eb 3f                	jmp    5e2228
  5e21e9:	83 45 fc 01          	add    DWORD PTR [rbp-0x4],0x1
  5e21ed:	83 7d fc 02          	cmp    DWORD PTR [rbp-0x4],0x2
  5e21f1:	0f 9e c0             	setle  al
  5e21f4:	84 c0                	test   al,al
  5e21f6:	75 8f                	jne    5e2187
  5e21f8:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5e21fc:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  5e21ff:	89 50 78             	mov    DWORD PTR [rax+0x78],edx
  5e2202:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5e2206:	8b 55 e0             	mov    edx,DWORD PTR [rbp-0x20]
  5e2209:	89 90 84 00 00 00    	mov    DWORD PTR [rax+0x84],edx
  5e220f:	48 8b 05 b2 c2 8a 01 	mov    rax,QWORD PTR [rip+0x18ac2b2]        # 1e8e4c8
  5e2216:	8b 50 1c             	mov    edx,DWORD PTR [rax+0x1c]
  5e2219:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5e221d:	89 90 90 00 00 00    	mov    DWORD PTR [rax+0x90],edx
  5e2223:	b8 01 00 00 00       	mov    eax,0x1
  5e2228:	c9                   	leave
  5e2229:	c3                   	ret
