
cloudlane-task-native-inventory/derived.data:     file format elf64-x86-64


Disassembly of section .text:

00000000006aa77e <_ZN6KSkill20SprintEffectCallbackEiibiii@@Base+0x99c>:
  6aa77e:	55                   	push   rbp
  6aa77f:	48 89 e5             	mov    rbp,rsp
  6aa782:	53                   	push   rbx
  6aa783:	48 83 ec 28          	sub    rsp,0x28
  6aa787:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  6aa78b:	48 89 75 e0          	mov    QWORD PTR [rbp-0x20],rsi
  6aa78f:	89 55 dc             	mov    DWORD PTR [rbp-0x24],edx
  6aa792:	89 4d d8             	mov    DWORD PTR [rbp-0x28],ecx
  6aa795:	44 89 45 d4          	mov    DWORD PTR [rbp-0x2c],r8d
  6aa799:	83 7d d4 00          	cmp    DWORD PTR [rbp-0x2c],0x0
  6aa79d:	75 19                	jne    6aa7b8 <_ZN6KSkill20SprintEffectCallbackEiibiii@@Base+0x9d6>
  6aa79f:	8b 4d d8             	mov    ecx,DWORD PTR [rbp-0x28]
  6aa7a2:	8b 55 dc             	mov    edx,DWORD PTR [rbp-0x24]
  6aa7a5:	48 8b 5d e0          	mov    rbx,QWORD PTR [rbp-0x20]
  6aa7a9:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6aa7ad:	48 89 de             	mov    rsi,rbx
  6aa7b0:	48 89 c7             	mov    rdi,rax
  6aa7b3:	e8 fe b1 ff ff       	call   6a59b6 <_ZN10KMissleSetD1Ev@@Base+0x106c4>
  6aa7b8:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6aa7bb:	48 8b 4d e8          	mov    rcx,QWORD PTR [rbp-0x18]
  6aa7bf:	48 63 d0             	movsxd rdx,eax
  6aa7c2:	48 89 d0             	mov    rax,rdx
  6aa7c5:	48 c1 e0 02          	shl    rax,0x2
  6aa7c9:	48 01 d0             	add    rax,rdx
  6aa7cc:	48 01 c0             	add    rax,rax
  6aa7cf:	48 01 d0             	add    rax,rdx
  6aa7d2:	48 c1 e0 05          	shl    rax,0x5
  6aa7d6:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  6aa7da:	48 05 90 00 00 00    	add    rax,0x90
  6aa7e0:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  6aa7e3:	85 c0                	test   eax,eax
  6aa7e5:	75 48                	jne    6aa82f <_ZN6KSkill20SprintEffectCallbackEiibiii@@Base+0xa4d>
  6aa7e7:	8b 4d dc             	mov    ecx,DWORD PTR [rbp-0x24]
  6aa7ea:	8b 55 d8             	mov    edx,DWORD PTR [rbp-0x28]
  6aa7ed:	48 8b 5d e0          	mov    rbx,QWORD PTR [rbp-0x20]
  6aa7f1:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6aa7f5:	48 89 de             	mov    rsi,rbx
  6aa7f8:	48 89 c7             	mov    rdi,rax
  6aa7fb:	e8 00 ba ff ff       	call   6a6200 <_ZN10KMissleSetD1Ev@@Base+0x10f0e>
  6aa800:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6aa803:	48 8b 4d e8          	mov    rcx,QWORD PTR [rbp-0x18]
  6aa807:	48 63 d0             	movsxd rdx,eax
  6aa80a:	48 89 d0             	mov    rax,rdx
  6aa80d:	48 c1 e0 02          	shl    rax,0x2
  6aa811:	48 01 d0             	add    rax,rdx
  6aa814:	48 01 c0             	add    rax,rax
  6aa817:	48 01 d0             	add    rax,rdx
  6aa81a:	48 c1 e0 05          	shl    rax,0x5
  6aa81e:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  6aa822:	48 05 90 00 00 00    	add    rax,0x90
  6aa828:	c7 40 08 01 00 00 00 	mov    DWORD PTR [rax+0x8],0x1
  6aa82f:	b8 01 00 00 00       	mov    eax,0x1
  6aa834:	48 83 c4 28          	add    rsp,0x28
  6aa838:	5b                   	pop    rbx
  6aa839:	c9                   	leave
  6aa83a:	c3                   	ret
