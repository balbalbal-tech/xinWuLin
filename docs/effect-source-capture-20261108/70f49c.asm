
../missile-region-audit-20261108/derived.data:     file format binary


Disassembly of section .data:

000000000070f49c <.data+0x30f49c>:
  70f49c:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  70f4a0:	c7 40 28 00 00 00 00 	mov    DWORD PTR [rax+0x28],0x0
  70f4a7:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  70f4ab:	c7 40 24 00 00 00 00 	mov    DWORD PTR [rax+0x24],0x0
  70f4b2:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  70f4b6:	8b 55 40             	mov    edx,DWORD PTR [rbp+0x40]
  70f4b9:	89 50 38             	mov    DWORD PTR [rax+0x38],edx
  70f4bc:	48 c7 45 e0 00 00 00 	mov    QWORD PTR [rbp-0x20],0x0
  70f4c3:	00
  70f4c4:	83 7d 30 00          	cmp    DWORD PTR [rbp+0x30],0x0
  70f4c8:	0f 8e 96 00 00 00    	jle    0x70f564
  70f4ce:	48 8b 05 f3 ef 77 01 	mov    rax,QWORD PTR [rip+0x177eff3]        # 0x1e8e4c8
  70f4d5:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  70f4dc:	8b 55 30             	mov    edx,DWORD PTR [rbp+0x30]
  70f4df:	89 d6                	mov    esi,edx
  70f4e1:	48 89 c7             	mov    rdi,rax
  70f4e4:	e8 45 bf da ff       	call   0x4bb42e
  70f4e9:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  70f4ed:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  70f4f2:	74 70                	je     0x70f564
  70f4f4:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  70f4f8:	8b 55 30             	mov    edx,DWORD PTR [rbp+0x30]
  70f4fb:	89 50 28             	mov    DWORD PTR [rax+0x28],edx
  70f4fe:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  70f502:	48 89 c7             	mov    rdi,rax
  70f505:	e8 c0 a9 da ff       	call   0x4b9eca
  70f50a:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  70f50e:	89 42 24             	mov    DWORD PTR [rdx+0x24],eax
