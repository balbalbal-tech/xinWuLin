
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000e0b0fa:
  e0b0fa:	55                   	push   rbp
  e0b0fb:	48 89 e5             	mov    rbp,rsp
  e0b0fe:	48 83 ec 30          	sub    rsp,0x30
  e0b102:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  e0b106:	48 89 75 e0          	mov    QWORD PTR [rbp-0x20],rsi
  e0b10a:	48 89 55 d8          	mov    QWORD PTR [rbp-0x28],rdx
  e0b10e:	c7 45 f0 00 00 00 00 	mov    DWORD PTR [rbp-0x10],0x0
  e0b115:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  e0b119:	8b 80 fc 0e 00 00    	mov    eax,DWORD PTR [rax+0xefc]
  e0b11f:	85 c0                	test   eax,eax
  e0b121:	0f 84 bb 00 00 00    	je     e0b1e2
  e0b127:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  e0b12b:	8b 88 fc 0e 00 00    	mov    ecx,DWORD PTR [rax+0xefc]
  e0b131:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  e0b135:	8b 50 7c             	mov    edx,DWORD PTR [rax+0x7c]
  e0b138:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  e0b13c:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  e0b13f:	89 c6                	mov    esi,eax
  e0b141:	48 8b 05 a0 18 08 01 	mov    rax,QWORD PTR [rip+0x10818a0]        # 1e8c9e8
  e0b148:	48 8d b8 20 34 00 00 	lea    rdi,[rax+0x3420]
  e0b14f:	e8 b6 62 83 ff       	call   64140a
  e0b154:	89 45 f4             	mov    DWORD PTR [rbp-0xc],eax
  e0b157:	48 8b 05 6a 33 08 01 	mov    rax,QWORD PTR [rip+0x108336a]        # 1e8e4c8
  e0b15e:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  e0b165:	8b 55 f4             	mov    edx,DWORD PTR [rbp-0xc]
  e0b168:	89 d6                	mov    esi,edx
  e0b16a:	48 89 c7             	mov    rdi,rax
  e0b16d:	e8 bc 02 6b ff       	call   4bb42e
  e0b172:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  e0b176:	48 83 7d f8 00       	cmp    QWORD PTR [rbp-0x8],0x0
  e0b17b:	74 65                	je     e0b1e2
  e0b17d:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  e0b181:	be 05 00 00 00       	mov    esi,0x5
  e0b186:	48 89 c7             	mov    rdi,rax
  e0b189:	e8 78 97 6c ff       	call   4d4906
  e0b18e:	85 c0                	test   eax,eax
  e0b190:	75 41                	jne    e0b1d3
  e0b192:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  e0b196:	be 06 00 00 00       	mov    esi,0x6
  e0b19b:	48 89 c7             	mov    rdi,rax
  e0b19e:	e8 63 97 6c ff       	call   4d4906
  e0b1a3:	85 c0                	test   eax,eax
  e0b1a5:	75 2c                	jne    e0b1d3
  e0b1a7:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  e0b1ab:	be 00 00 08 00       	mov    esi,0x80000
  e0b1b0:	48 89 c7             	mov    rdi,rax
  e0b1b3:	e8 2a 97 6c ff       	call   4d48e2
  e0b1b8:	85 c0                	test   eax,eax
  e0b1ba:	75 17                	jne    e0b1d3
  e0b1bc:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  e0b1c0:	48 89 c7             	mov    rdi,rax
  e0b1c3:	e8 52 5a 7c ff       	call   5d0c1a
  e0b1c8:	85 c0                	test   eax,eax
  e0b1ca:	75 07                	jne    e0b1d3
  e0b1cc:	b8 01 00 00 00       	mov    eax,0x1
  e0b1d1:	eb 05                	jmp    e0b1d8
  e0b1d3:	b8 00 00 00 00       	mov    eax,0x0
  e0b1d8:	84 c0                	test   al,al
  e0b1da:	74 06                	je     e0b1e2
  e0b1dc:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  e0b1df:	89 45 f0             	mov    DWORD PTR [rbp-0x10],eax
  e0b1e2:	8b 45 f0             	mov    eax,DWORD PTR [rbp-0x10]
  e0b1e5:	c9                   	leave
  e0b1e6:	c3                   	ret
