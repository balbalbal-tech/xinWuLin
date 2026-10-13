
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000669114:
  669114:	55                   	push   rbp
  669115:	48 89 e5             	mov    rbp,rsp
  669118:	48 83 ec 40          	sub    rsp,0x40
  66911c:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  669120:	89 75 d4             	mov    DWORD PTR [rbp-0x2c],esi
  669123:	48 89 55 c8          	mov    QWORD PTR [rbp-0x38],rdx
  669127:	89 4d c4             	mov    DWORD PTR [rbp-0x3c],ecx
  66912a:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  66912e:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  669132:	48 8b 05 8f 53 82 01 	mov    rax,QWORD PTR [rip+0x182538f]        # 1e8e4c8
  669139:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  669140:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  669143:	89 d6                	mov    esi,edx
  669145:	48 89 c7             	mov    rdi,rax
  669148:	e8 ef bd e6 ff       	call   4d4f3c
  66914d:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  669151:	48 83 7d f0 00       	cmp    QWORD PTR [rbp-0x10],0x0
  669156:	74 4a                	je     6691a2
  669158:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  66915c:	8b 40 01             	mov    eax,DWORD PTR [rax+0x1]
  66915f:	25 ff ff 00 00       	and    eax,0xffff
  669164:	89 45 fc             	mov    DWORD PTR [rbp-0x4],eax
  669167:	83 7d fc 00          	cmp    DWORD PTR [rbp-0x4],0x0
  66916b:	75 20                	jne    66918d
  66916d:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  669171:	48 89 c7             	mov    rdi,rax
  669174:	e8 e3 da e7 ff       	call   4e6c5c
  669179:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  66917d:	48 05 58 60 00 00    	add    rax,0x6058
  669183:	48 89 c7             	mov    rdi,rax
  669186:	e8 bb ef 01 00       	call   688146
  66918b:	eb 15                	jmp    6691a2
  66918d:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  669191:	8b 50 01             	mov    edx,DWORD PTR [rax+0x1]
  669194:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  669198:	89 d6                	mov    esi,edx
  66919a:	48 89 c7             	mov    rdi,rax
  66919d:	e8 24 da e7 ff       	call   4e6bc6
  6691a2:	c9                   	leave
  6691a3:	c3                   	ret
