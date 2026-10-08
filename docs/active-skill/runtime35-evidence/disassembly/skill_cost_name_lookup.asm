
/workspace/scratch/82170c2f696a/inputs/original-gs-static-20261006/SO2GameSvrD.unpacked:     file format elf64-x86-64


Disassembly of section .text:

00000000006a6aa3 <_ZN10KMissleSetD1Ev@@Base+0x117b1>:
  6a6aa3:	c7 45 e0 00 00 00 00 	mov    DWORD PTR [rbp-0x20],0x0
  6a6aaa:	eb 74                	jmp    6a6b20 <_ZN10KMissleSetD1Ev@@Base+0x1182e>
  6a6aac:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  6a6aaf:	48 98                	cdqe
  6a6ab1:	48 89 c2             	mov    rdx,rax
  6a6ab4:	48 c1 e2 05          	shl    rdx,0x5
  6a6ab8:	48 8d 05 81 e2 d0 00 	lea    rax,[rip+0xd0e281]        # 13b4d40 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x51840>
  6a6abf:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6a6ac3:	48 89 c2             	mov    rdx,rax
  6a6ac6:	48 8d 85 40 fc ff ff 	lea    rax,[rbp-0x3c0]
  6a6acd:	48 89 d6             	mov    rsi,rdx
  6a6ad0:	48 89 c7             	mov    rdi,rax
  6a6ad3:	e8 40 51 da ff       	call   44bc18 <strcmp@plt>
  6a6ad8:	85 c0                	test   eax,eax
  6a6ada:	75 40                	jne    6a6b1c <_ZN10KMissleSetD1Ev@@Base+0x1182a>
  6a6adc:	8b 85 2c fc ff ff    	mov    eax,DWORD PTR [rbp-0x3d4]
  6a6ae2:	8b 55 e0             	mov    edx,DWORD PTR [rbp-0x20]
  6a6ae5:	83 c2 19             	add    edx,0x19
  6a6ae8:	8b 5d ac             	mov    ebx,DWORD PTR [rbp-0x54]
  6a6aeb:	48 8b 8d 38 fc ff ff 	mov    rcx,QWORD PTR [rbp-0x3c8]
  6a6af2:	48 63 f2             	movsxd rsi,edx
  6a6af5:	48 63 d0             	movsxd rdx,eax
  6a6af8:	48 89 d0             	mov    rax,rdx
  6a6afb:	48 c1 e0 02          	shl    rax,0x2
  6a6aff:	48 01 d0             	add    rax,rdx
  6a6b02:	48 01 c0             	add    rax,rax
  6a6b05:	48 01 d0             	add    rax,rdx
  6a6b08:	48 c1 e0 03          	shl    rax,0x3
  6a6b0c:	48 01 f0             	add    rax,rsi
  6a6b0f:	48 83 c0 24          	add    rax,0x24
  6a6b13:	89 5c 81 08          	mov    DWORD PTR [rcx+rax*4+0x8],ebx
  6a6b17:	e9 c1 00 00 00       	jmp    6a6bdd <_ZN10KMissleSetD1Ev@@Base+0x118eb>
  6a6b1c:	83 45 e0 01          	add    DWORD PTR [rbp-0x20],0x1
  6a6b20:	83 7d e0 25          	cmp    DWORD PTR [rbp-0x20],0x25
  6a6b24:	0f 9e c0             	setle  al
  6a6b27:	84 c0                	test   al,al
  6a6b29:	75 81                	jne    6a6aac <_ZN10KMissleSetD1Ev@@Base+0x117ba>
